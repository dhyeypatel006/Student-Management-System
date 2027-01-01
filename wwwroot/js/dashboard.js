(function () {
    'use strict';

    if (typeof Chart === 'undefined') return;

    Chart.defaults.font.family = "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif";
    Chart.defaults.color = '#64748b';

    // 1. Students by Course (Bar Chart)
    const courseCanvas = document.getElementById('courseDistributionChart');
    if (courseCanvas) {
        const labels = JSON.parse(courseCanvas.getAttribute('data-labels') || '[]');
        const names = JSON.parse(courseCanvas.getAttribute('data-names') || '[]');
        const counts = JSON.parse(courseCanvas.getAttribute('data-counts') || '[]');

        new Chart(courseCanvas, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Enrolled Students',
                    data: counts,
                    backgroundColor: [
                        'rgba(79, 70, 229, 0.85)',
                        'rgba(14, 165, 233, 0.85)',
                        'rgba(16, 185, 129, 0.85)',
                        'rgba(139, 92, 246, 0.85)',
                        'rgba(245, 158, 11, 0.85)',
                        'rgba(236, 72, 153, 0.85)'
                    ],
                    borderRadius: 8,
                    borderSkipped: false,
                    maxBarThickness: 48
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: '#0f172a',
                        padding: 12,
                        cornerRadius: 8,
                        callbacks: {
                            title: function (items) {
                                const idx = items[0].dataIndex;
                                return names[idx] ? names[idx] + ' (' + labels[idx] + ')' : labels[idx];
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: { font: { weight: 600 } }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: { precision: 0 },
                        grid: { color: '#f1f5f9' }
                    }
                }
            }
        });
    }

    // 2. Active vs Inactive Split (Doughnut Chart)
    const statusCanvas = document.getElementById('statusSplitChart');
    if (statusCanvas) {
        const active = parseInt(statusCanvas.getAttribute('data-active') || '0', 10);
        const inactive = parseInt(statusCanvas.getAttribute('data-inactive') || '0', 10);
        const hasData = (active + inactive) > 0;

        new Chart(statusCanvas, {
            type: 'doughnut',
            data: {
                labels: hasData ? ['Active', 'Inactive'] : ['No Data'],
                datasets: [{
                    data: hasData ? [active, inactive] : [1],
                    backgroundColor: hasData ? ['#10b981', '#cbd5e1'] : ['#e2e8f0'],
                    borderWidth: 0,
                    hoverOffset: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '68%',
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            usePointStyle: true,
                            pointStyle: 'circle',
                            padding: 16,
                            font: { weight: 500, size: 12 }
                        }
                    },
                    tooltip: {
                        enabled: hasData,
                        backgroundColor: '#0f172a',
                        padding: 10,
                        cornerRadius: 8
                    }
                }
            }
        });
    }

    // 3. 6-Month Registration Trend (Line/Area Chart)
    const trendCanvas = document.getElementById('monthlyTrendChart');
    if (trendCanvas) {
        const labels = JSON.parse(trendCanvas.getAttribute('data-labels') || '[]');
        const counts = JSON.parse(trendCanvas.getAttribute('data-counts') || '[]');

        const ctx = trendCanvas.getContext('2d');
        const gradient = ctx.createLinearGradient(0, 0, 0, 220);
        gradient.addColorStop(0, 'rgba(79, 70, 229, 0.25)');
        gradient.addColorStop(1, 'rgba(79, 70, 229, 0.01)');

        new Chart(trendCanvas, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'New Registrations',
                    data: counts,
                    borderColor: '#4f46e5',
                    backgroundColor: gradient,
                    borderWidth: 2.5,
                    tension: 0.35,
                    fill: true,
                    pointBackgroundColor: '#ffffff',
                    pointBorderColor: '#4f46e5',
                    pointBorderWidth: 2.5,
                    pointRadius: 4,
                    pointHoverRadius: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: '#0f172a',
                        padding: 10,
                        cornerRadius: 8
                    }
                },
                scales: {
                    x: {
                        grid: { display: false }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: { precision: 0 },
                        grid: { color: '#f1f5f9' }
                    }
                }
            }
        });
    }
})();
