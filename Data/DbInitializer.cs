using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Models;

namespace Student_Management_System.Data
{
    /// <summary>
    /// Applies pending migrations and seeds the initial admin user, courses, and sample students idempotently.
    /// </summary>
    public static class DbInitializer
    {
        public const string AdminRoleName = "Admin";

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
            var configuration = services.GetRequiredService<IConfiguration>();
            var db = services.GetRequiredService<ApplicationDbContext>();

            try
            {
                await db.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<AdminUser>>();

                await SeedAdminAsync(roleManager, userManager, configuration, logger);
                await SeedCoursesAndStudentsAsync(db, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw;
            }
        }

        private static async Task SeedAdminAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<AdminUser> userManager,
            IConfiguration configuration,
            ILogger logger)
        {
            if (!await roleManager.RoleExistsAsync(AdminRoleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(AdminRoleName));
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create Admin role: {errors}");
                }
            }

            var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@sms.edu";
            var adminPassword = configuration["SeedAdmin:Password"] ?? "Admin@12345";
            var adminName = configuration["SeedAdmin:FullName"] ?? "Dr. Bhumi Patel";

            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin is null)
            {
                var admin = new AdminUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = adminName,
                    Department = "Academic Administration",
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to seed admin user: {errors}");
                }

                await userManager.AddToRoleAsync(admin, AdminRoleName);
                logger.LogInformation("Seeded default admin account: {Email}", adminEmail);
            }
            else if (!await userManager.IsInRoleAsync(existingAdmin, AdminRoleName))
            {
                await userManager.AddToRoleAsync(existingAdmin, AdminRoleName);
            }
        }

        private static async Task SeedCoursesAndStudentsAsync(ApplicationDbContext db, ILogger logger)
        {
            if (!await db.Courses.AnyAsync())
            {
                var courses = new List<Course>
                {
                    new()
                    {
                        CourseCode = "CS-301",
                        Name = "Computer Science",
                        Department = "Engineering & Computing",
                        Description = "Core foundations in algorithms, operating systems, databases, distributed systems, and modern software architecture.",
                        DurationMonths = 36,
                        Credits = 12,
                        MaxCapacity = 60,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-8)
                    },
                    new()
                    {
                        CourseCode = "DS-204",
                        Name = "Data Science & AI",
                        Department = "Applied Mathematics",
                        Description = "Applied statistics, machine learning pipelines, neural networks, data visualization, and responsible AI engineering.",
                        DurationMonths = 24,
                        Credits = 10,
                        MaxCapacity = 45,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-8)
                    },
                    new()
                    {
                        CourseCode = "SE-402",
                        Name = "Software Engineering",
                        Department = "Engineering & Computing",
                        Description = "Full-stack web development, cloud-native deployment, automated testing, CI/CD, and agile team delivery.",
                        DurationMonths = 24,
                        Credits = 10,
                        MaxCapacity = 50,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-7)
                    },
                    new()
                    {
                        CourseCode = "CY-210",
                        Name = "Cybersecurity",
                        Department = "Information Security",
                        Description = "Network defense, cryptography, ethical hacking, incident response, and secure application design.",
                        DurationMonths = 18,
                        Credits = 8,
                        MaxCapacity = 40,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-7)
                    },
                    new()
                    {
                        CourseCode = "BA-105",
                        Name = "Business Analytics",
                        Department = "Management Studies",
                        Description = "Financial modeling, enterprise BI dashboards, operations research, and strategic decision analytics.",
                        DurationMonths = 18,
                        Credits = 6,
                        MaxCapacity = 50,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-6)
                    },
                    new()
                    {
                        CourseCode = "UX-112",
                        Name = "UI/UX & Product Design",
                        Department = "Design & Media",
                        Description = "Human-centered research, wireframing, design systems, interactive prototyping, and accessibility standards.",
                        DurationMonths = 12,
                        Credits = 6,
                        MaxCapacity = 35,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMonths(-6)
                    }
                };

                db.Courses.AddRange(courses);
                await db.SaveChangesAsync();
                logger.LogInformation("Seeded {Count} sample courses.", courses.Count);
            }

            if (await db.Students.AnyAsync())
            {
                return;
            }

            var courseMap = await db.Courses.ToDictionaryAsync(c => c.CourseCode, c => c.Id);
            var today = DateOnly.FromDateTime(DateTime.Today);

            var seedData = new (string Name, string Email, string Phone, Gender Gender, DateOnly Dob, string Address, string CourseCode, int DaysAgo, StudentStatus Status)[]
            {
                ("Aarav Sharma", "aarav.sharma@campus.edu", "+91 98251 10411", Gender.Male, new(2004, 3, 14), "12 Sunrise Residency, Navrangpura, Ahmedabad", "CS-301", 162, StudentStatus.Active),
                ("Diya Mehta", "diya.mehta@campus.edu", "+91 98982 23104", Gender.Female, new(2005, 7, 22), "45 Green Park Society, Satellite, Ahmedabad", "DS-204", 154, StudentStatus.Active),
                ("Rohan Verma", "rohan.verma@campus.edu", "+91 97124 88320", Gender.Male, new(2003, 11, 5), "88 Riverfront Enclave, Vadodara", "SE-402", 142, StudentStatus.Active),
                ("Ananya Iyer", "ananya.iyer@campus.edu", "+91 99091 45218", Gender.Female, new(2004, 1, 29), "19 Lotus Towers, Adajan, Surat", "CS-301", 131, StudentStatus.Active),
                ("Kabir Nair", "kabir.nair@campus.edu", "+91 98201 77412", Gender.Male, new(2004, 9, 10), "304 Emerald Heights, Rajkot", "CY-210", 120, StudentStatus.Inactive),
                ("Priya Deshmukh", "priya.deshmukh@campus.edu", "+91 96623 51908", Gender.Female, new(2005, 4, 17), "7 Shanti Nagar, Gandhinagar", "UX-112", 109, StudentStatus.Active),
                ("Vikram Joshi", "vikram.joshi@campus.edu", "+91 98795 33216", Gender.Male, new(2003, 6, 8), "52 Heritage Villa, Bopal, Ahmedabad", "BA-105", 98, StudentStatus.Active),
                ("Sneha Kulkarni", "sneha.kulkarni@campus.edu", "+91 97250 61842", Gender.Female, new(2004, 12, 3), "14 Magnolia Court, Vesu, Surat", "DS-204", 89, StudentStatus.Active),
                ("Arjun Malhotra", "arjun.malhotra@campus.edu", "+91 98254 90431", Gender.Male, new(2005, 2, 19), "61 Silver Oak Lane, Vastrapur, Ahmedabad", "SE-402", 77, StudentStatus.Inactive),
                ("Meera Krishnan", "meera.krishnan@campus.edu", "+91 99741 28563", Gender.Female, new(2004, 8, 25), "23 Coastal Breeze Apt, Bhavnagar", "CS-301", 65, StudentStatus.Active),
                ("Siddharth Rao", "siddharth.rao@campus.edu", "+91 98249 71205", Gender.Male, new(2003, 10, 12), "9 Academic Enclave, Anand", "CY-210", 54, StudentStatus.Active),
                ("Ishita Banerjee", "ishita.banerjee@campus.edu", "+91 95580 14729", Gender.Female, new(2005, 5, 30), "37 Park Avenue, Alkapuri, Vadodara", "UX-112", 43, StudentStatus.Active),
                ("Devang Trivedi", "devang.trivedi@campus.edu", "+91 98980 66234", Gender.Male, new(2004, 7, 1), "108 Harmony Flats, Prahlad Nagar, Ahmedabad", "DS-204", 35, StudentStatus.Inactive),
                ("Neha Kapoor", "neha.kapoor@campus.edu", "+91 97277 49182", Gender.Female, new(2004, 4, 9), "74 Maple Residency, Jamnagar", "BA-105", 26, StudentStatus.Active),
                ("Karan Gill", "karan.gill@campus.edu", "+91 98258 83017", Gender.Male, new(2005, 1, 15), "15 Cedar Block, Maninagar, Ahmedabad", "SE-402", 19, StudentStatus.Active),
                ("Riya Chatterjee", "riya.chatterjee@campus.edu", "+91 99132 54096", Gender.Female, new(2004, 6, 27), "29 Orion Towers, Gotri, Vadodara", "CS-301", 12, StudentStatus.Active),
                ("Alex Morgan", "alex.morgan@campus.edu", "+91 98790 21345", Gender.Other, new(2003, 12, 18), "63 Innovation Hub, Infocity, Gandhinagar", "CY-210", 6, StudentStatus.Active),
                ("Tanvi Solanki", "tanvi.solanki@campus.edu", "+91 96874 37810", Gender.Female, new(2005, 8, 4), "5 Blossom Street, Paldi, Ahmedabad", "DS-204", 2, StudentStatus.Inactive)
            };

            var students = new List<Student>(seedData.Length);
            foreach (var item in seedData)
            {
                var nextVal = await GetNextStudentSequenceValueAsync(db);
                var admissionDate = today.AddDays(-item.DaysAgo);
                var createdAt = admissionDate.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc);

                students.Add(new Student
                {
                    StudentCode = $"STU-{admissionDate.Year}-{nextVal:D4}",
                    FullName = item.Name,
                    Email = item.Email,
                    PhoneNumber = item.Phone,
                    Gender = item.Gender,
                    DateOfBirth = item.Dob,
                    Address = item.Address,
                    CourseId = courseMap[item.CourseCode],
                    AdmissionDate = admissionDate,
                    Status = item.Status,
                    CreatedAt = createdAt
                });
            }

            db.Students.AddRange(students);
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} sample students.", students.Count);
        }

        public static async Task<int> GetNextStudentSequenceValueAsync(ApplicationDbContext db)
        {
            var connection = db.Database.GetDbConnection();
            var shouldClose = connection.State != System.Data.ConnectionState.Open;
            if (shouldClose)
            {
                await connection.OpenAsync();
            }

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT NEXT VALUE FOR dbo.StudentCodeSeq;";
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            finally
            {
                if (shouldClose && connection.State == System.Data.ConnectionState.Open)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}
