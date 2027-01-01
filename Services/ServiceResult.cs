namespace Student_Management_System.Services
{
    public sealed record ServiceResult(bool Succeeded, string? ErrorMessage = null)
    {
        public static ServiceResult Ok() => new(true);
        public static ServiceResult Fail(string message) => new(false, message);
    }

    public sealed record ServiceResult<T>(bool Succeeded, T? Value = default, string? ErrorMessage = null)
    {
        public static ServiceResult<T> Ok(T value) => new(true, value);
        public static ServiceResult<T> Fail(string message) => new(false, default, message);
    }
}
