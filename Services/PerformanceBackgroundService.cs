////////using Microsoft.Extensions.Hosting;
////////using Microsoft.Extensions.Logging;
////////using System;
////////using System.Threading;
////////using System.Threading.Tasks;

////////namespace SmartPerformanceAPI.Services
////////{
////////    public class PerformanceBackgroundService : BackgroundService
////////    {
////////        private readonly ILogger<PerformanceBackgroundService> _logger;
////////        private readonly IEmailService _emailService;

////////        public PerformanceBackgroundService(
////////            ILogger<PerformanceBackgroundService> logger,
////////            IEmailService emailService)
////////        {
////////            _logger = logger;
////////            _emailService = emailService;
////////        }

////////        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
////////        {
////////            _logger.LogInformation("Background Service started at: {time}", DateTimeOffset.Now);

////////            while (!stoppingToken.IsCancellationRequested)
////////            {
////////                try
////////                {
////////                    // مثال: إرسال تقرير عبر الإيميل
////////                    await _emailService.SendEmailAsync(
////////                        "test@example.com",
////////                        "Performance Report",
////////                        "This is a background performance check.");

////////                    _logger.LogInformation("Email sent at: {time}", DateTimeOffset.Now);
////////                }
////////                catch (Exception ex)
////////                {
////////                    _logger.LogError(ex, "Error while sending performance report.");
////////                }

////////                // انتظر دقيقة قبل إعادة التنفيذ
////////                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
////////            }
////////        }
////////    }
////////}

//////using Microsoft.Extensions.DependencyInjection;

//////public class PerformanceBackgroundService : BackgroundService
//////{
//////    private readonly ILogger<PerformanceBackgroundService> _logger;
//////    private readonly IServiceScopeFactory _scopeFactory;

//////    public PerformanceBackgroundService(
//////        ILogger<PerformanceBackgroundService> logger,
//////        IServiceScopeFactory scopeFactory)
//////    {
//////        _logger = logger;
//////        _scopeFactory = scopeFactory;
//////    }

//////    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//////    {
//////        _logger.LogInformation("Background Service started at: {time}", DateTimeOffset.Now);

//////        while (!stoppingToken.IsCancellationRequested)
//////        {
//////            try
//////            {
//////                using var scope = _scopeFactory.CreateScope();
//////                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

//////                //await emailService.SendEmailAsync(
//////                //    "abdoali123090@gmail.com",
//////                //    "Performance Report",
//////                //    "This is a background performance check.");
//////                                await emailService.SendEmailWithAttachmentAsync(
//////                    "abdoali123090@gmail.com",
//////                    "Performance Report",
//////                    "This is a background performance check.",
//////                    File.ReadAllBytes("path/to/PerformanceReport.xlsx"),
//////                    "PerformanceReport.xlsx"
//////                );



//////                _logger.LogInformation("Email sent at: {time}", DateTimeOffset.Now);
//////            }
//////            catch (Exception ex)
//////            {
//////                _logger.LogError(ex, "Error while sending performance report.");
//////            }

//////            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
//////        }
//////    }
//////}

////using Microsoft.Extensions.DependencyInjection;
////using Microsoft.Extensions.Hosting;
////using Microsoft.Extensions.Logging;
////using System;
////using System.IO;
////using System.Threading;
////using System.Threading.Tasks;

////public class PerformanceBackgroundService : BackgroundService
////{
////    private readonly ILogger<PerformanceBackgroundService> _logger;
////    private readonly IServiceScopeFactory _scopeFactory;

////    public PerformanceBackgroundService(
////        ILogger<PerformanceBackgroundService> logger,
////        IServiceScopeFactory scopeFactory)
////    {
////        _logger = logger;
////        _scopeFactory = scopeFactory;
////    }

////    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
////    {
////        _logger.LogInformation("Background Service started at: {time}", DateTimeOffset.Now);

////        while (!stoppingToken.IsCancellationRequested)
////        {
////            try
////            {
////                using var scope = _scopeFactory.CreateScope();
////                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

////                // المسار الكامل للملف
////                string excelPath = Path.Combine(AppContext.BaseDirectory, "PerformanceReport.xlsx");

////                if (File.Exists(excelPath))
////                {
////                    var fileBytes = File.ReadAllBytes(excelPath);

////                    await emailService.SendEmailWithAttachmentAsync(
////                        "abdoali123090@gmail.com",
////                        "Performance Report",
////                        "This is a background performance check with Excel report attached.",
////                        fileBytes,
////                        "PerformanceReport.xlsx"
////                    );

////                    _logger.LogInformation("Email with attachment sent at: {time}", DateTimeOffset.Now);
////                }
////                else
////                {
////                    _logger.LogWarning("Excel file not found at path: {path}", excelPath);
////                }
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error while sending performance report.");
////            }

////            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
////        }
////    }
////}

//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.DependencyInjection;
//using System;
//using System.IO;
//using System.Threading;
//using System.Threading.Tasks;

//public class PerformanceBackgroundService : BackgroundService
//{
//    private readonly ILogger<PerformanceBackgroundService> _logger;
//    private readonly IServiceScopeFactory _scopeFactory;

//    public PerformanceBackgroundService(
//        ILogger<PerformanceBackgroundService> logger,
//        IServiceScopeFactory scopeFactory)
//    {
//        _logger = logger;
//        _scopeFactory = scopeFactory;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        _logger.LogInformation("Background Service started at: {time}", DateTimeOffset.Now);

//        while (!stoppingToken.IsCancellationRequested)
//        {
//            try
//            {
//                using var scope = _scopeFactory.CreateScope();
//                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

//                // المسار الكامل للملف
//                string excelPath = Path.Combine(AppContext.BaseDirectory, "PerformanceReport.xlsx");

//                if (File.Exists(excelPath))
//                {
//                    var fileBytes = File.ReadAllBytes(excelPath);

//                    await emailService.SendEmailWithAttachmentAsync(
//                        "abdoali123090@gmail.com",
//                        "Performance Report",
//                        $"Automatic performance report generated at {DateTime.Now}",
//                        fileBytes,
//                        "PerformanceReport.xlsx"
//                    );

//                    _logger.LogInformation("Email with attachment sent at: {time}", DateTimeOffset.Now);
//                }
//                else
//                {
//                    _logger.LogWarning("Excel file not found at path: {path}", excelPath);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error while sending performance report with attachment.");
//            }

//            // ينتظر دقيقة قبل التكرار
//            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
//        }
//    }
//}


using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public class PerformanceBackgroundService : BackgroundService
{
    private readonly ILogger<PerformanceBackgroundService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public PerformanceBackgroundService(
        ILogger<PerformanceBackgroundService> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Performance Background Service started at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                // Full path to the Excel file
                string excelPath = Path.Combine(AppContext.BaseDirectory, "PerformanceReport.xlsx");
                byte[]? fileBytes = null;

                if (File.Exists(excelPath))
                {
                    fileBytes = File.ReadAllBytes(excelPath);
                    _logger.LogInformation("Excel file found at {path}", excelPath);
                }
                else
                {
                    _logger.LogWarning("Excel file not found at {path}, sending email without attachment.", excelPath);
                }

                // Send email (with or without attachment)
                if (fileBytes != null)
                {
                    await emailService.SendEmailWithAttachmentAsync(
                        "mohammedshwabi@gmail.com",
                        "Performance Report",
                        $"Automatic performance report generated at {DateTime.Now}",
                        fileBytes,
                        "PerformanceReport.xlsx"
                    );
                    _logger.LogInformation("Email with attachment sent at: {time}", DateTimeOffset.Now);
                }
                else
                {
                    await emailService.SendEmailAsync(
                        "mohammedshwabi@gmail.com",
                        "Performance Report",
                        $"Automatic performance report generated at {DateTime.Now}. Attachment not found."
                    );
                    _logger.LogInformation("Email without attachment sent at: {time}", DateTimeOffset.Now);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending performance report.");
            }

            // Wait one minute before next run
            //await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}




