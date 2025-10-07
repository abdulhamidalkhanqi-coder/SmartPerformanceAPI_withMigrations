
////using System.Net;
////using System.Net.Http;
////using System.Net.Mail;
////using System.Threading.Tasks;

////namespace SmartPerformanceAPI.Services
////{
////    public interface IEmailService
////    {
////        Task SendEmailAsync(string toEmail, string subject, string body);
////        Task SendEmailAsync(object email, string subject, string body);
////        Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName);
////    }

////    public class EmailService : IEmailService
////    {
////        private readonly IConfiguration _config;

////        //private readonly IConfiguration _config;

////        public EmailService(IConfiguration config)
////        {
////            _config = config;
////        }

////        public async Task SendEmailAsync(string toEmail, string subject, string body)
////        {
////            // الحصول على القيم من IConfiguration مع التحقق من null
////            string? host = _config["Email:Smtp:Host"];
////            string? portString = _config["Email:Smtp:Port"];
////            string? username = _config["Email:Smtp:Username"];
////            string? password = _config["Email:Smtp:Password"];
////            string? fromAddress = _config["Email:Smtp:From"];

////            if (string.IsNullOrWhiteSpace(host) ||
////                string.IsNullOrWhiteSpace(portString) ||
////                string.IsNullOrWhiteSpace(username) ||
////                string.IsNullOrWhiteSpace(password) ||
////                string.IsNullOrWhiteSpace(fromAddress))
////            {
////                throw new InvalidOperationException("SMTP configuration is missing or invalid.");
////            }

////            if (!int.TryParse(portString, out int port))
////            {
////                throw new InvalidOperationException("SMTP port is invalid.");
////            }

////            var smtpClient = new SmtpClient(host)
////            {
////                Port = port,
////                Credentials = new NetworkCredential(username, password),
////                EnableSsl = true,
////            };

////            //var mailMessage = new MailMessage
////            //{
////            //    From = new MailAddress(fromAddress),
////            //            //    Subject = subject,
////            //            //    Body = body,
////            //            //    IsBodyHtml = true
////            //            //};

////            var mailMessage = new MailMessage
////            {
////                From = new MailAddress(fromAddress),
////                Subject = subject,
////                Body = body,
////                IsBodyHtml = false   // نص عادي فقط
////            };


////            //    mailMessage.To.Add(toEmail);

////            //    await smtpClient.SendMailAsync(mailMessage);



////            //}

////            //public Task SendEmailAsync(object email, string subject, string body)
////            //{
////            //    throw new NotImplementedException();
////            //}

////            //إضافة المرفق
////            using var ms = new MemoryStream(attachment);
////            mailMessage.Attachments.Add(new Attachment(ms, fileName,
////                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));



////            await smtpClient.SendMailAsync(mailMessage);
////        }





////        public Task SendEmailAsync(object email, string subject, string body)
////        {
////            throw new NotImplementedException();
////        }

////        public Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName)
////        {
////            throw new NotImplementedException();
////        }
////    }
////}


//using DocumentFormat.OpenXml.Drawing;
//using Microsoft.Extensions.Configuration;
//using System.Net;
//using System.Net.Mail;
//using System.Threading.Tasks;

//namespace SmartPerformanceAPI.Services
//{
//    public interface IEmailService
//    {
//        Task SendEmailAsync(string toEmail, string subject, string body);
//        Task SendEmailAsync(object email, string subject, string body); // للـ overload (لو تحتاجه)
//        Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName);
//    }

//    public class EmailService : IEmailService
//    {
//        private readonly IConfiguration _config;

//        public EmailService(IConfiguration config)
//        {
//            _config = config;
//        }

//        // إرسال إيميل عادي
//        public async Task SendEmailAsync(string toEmail, string subject, string body)
//        {
//            string? host = _config["Email:Smtp:Host"];
//            string? portString = _config["Email:Smtp:Port"];
//            string? username = _config["Email:Smtp:Username"];
//            string? password = _config["Email:Smtp:Password"];
//            //string? fromAddress = _config["Email:Smtp:From"] ?? username; // fallback

//            //if (!int.TryParse(portString, out int port))
//            //    throw new InvalidOperationException("SMTP port is invalid.");

//            //using var smtpClient = new SmtpClient(host)
//            //{
//            //    Port = port,
//            //    Credentials = new NetworkCredential(username, password),
//            //    EnableSsl = true,
//            //};

//            //var mailMessage = new MailMessage
//            //{
//            //    From = new MailAddress(fromAddress),
//            //    Subject = subject,
//            //    Body = body,
//            //    IsBodyHtml = true
//            //};

//            //string? fromAddress = _config["Email:Smtp:From"] ?? username;

//            //if (string.IsNullOrWhiteSpace(fromAddress))
//            //{
//            //    throw new InvalidOperationException("SMTP 'From' address is missing or invalid in configuration.");
//            //}

//            //var mailMessage = new MailMessage
//            //{
//            //    From = new MailAddress(fromAddress),
//            //    Subject = subject,
//            //    Body = body,
//            //    IsBodyHtml = true
//            //};

//            //mailMessage.To.Add(toEmail);

//            //await smtpClient.SendMailAsync(mailMessage);
//            string? fromAddress = _config["Email:Smtp:From"] ?? username;

//            if (string.IsNullOrWhiteSpace(fromAddress))
//            {
//                throw new InvalidOperationException("SMTP 'From' address is missing or invalid in configuration.");
//            }

//            if (!int.TryParse(portString, out int port))
//                throw new InvalidOperationException("SMTP port is invalid.");

//            // إنشاء الـ SmtpClient
//            using var smtpClient = new SmtpClient(host)
//            {
//                Port = port,
//                Credentials = new NetworkCredential(username, password),
//                EnableSsl = true
//            };

//            var mailMessage = new MailMessage
//            {
//                From = new MailAddress(fromAddress),
//                Subject = subject,
//                Body = body,
//                IsBodyHtml = true
//            };

//            mailMessage.To.Add(toEmail);



//            // إرسال الرسالة
//            await smtpClient.SendMailAsync(mailMessage);


//        }

//        // للإيفاء بالـ interface (إذا ما تحتاجه تقدر تحذفه)
//        public Task SendEmailAsync(object email, string subject, string body)
//        {
//            throw new NotImplementedException();
//        }

//        // إرسال إيميل مع مرفق
//        public async Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName)
//        {
//            string? host = _config["Email:Smtp:Host"];
//            string? portString = _config["Email:Smtp:Port"];
//            string? username = _config["Email:Smtp:Username"];
//            string? password = _config["Email:Smtp:Password"];
//            //string? fromAddress = _config["Email:Smtp:From"] ?? username; // fallback

//            //if (!int.TryParse(portString, out int port))
//            //    throw new InvalidOperationException("SMTP port is invalid.");

//            //using var smtpClient = new SmtpClient(host)
//            //{
//            //    Port = port,
//            //    Credentials = new NetworkCredential(username, password),
//            //    EnableSsl = true,
//            //};

//            //var mailMessage = new MailMessage
//            //{
//            //    From = new MailAddress(fromAddress),
//            //    Subject = subject,
//            //    Body = body,
//            //    IsBodyHtml = true
//            //};
//            //    string? fromAddress = _config["Email:Smtp:From"] ?? username;

//            //    if (string.IsNullOrWhiteSpace(fromAddress))
//            //    {
//            //        throw new InvalidOperationException("SMTP 'From' address is missing or invalid in configuration.");
//            //    }

//            //    var mailMessage = new MailMessage
//            //    {
//            //        From = new MailAddress(fromAddress),
//            //        Subject = subject,
//            //        Body = body,
//            //        IsBodyHtml = true
//            //    };

//            //    mailMessage.To.Add(toEmail);

//            //    // إضافة المرفق من الـ byte[]
//            //    using var ms = new MemoryStream(attachmentBytes);
//            //    mailMessage.Attachments.Add(new Attachment(ms, fileName,
//            //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

//            //    await smtpClient.SendMailAsync(mailMessage);
//            //}
//            string? fromAddress = _config["Email:Smtp:From"] ?? username;

//            if (string.IsNullOrWhiteSpace(fromAddress))
//            {
//                throw new InvalidOperationException("SMTP 'From' address is missing or invalid in configuration.");
//            }

//            if (!int.TryParse(portString, out int port))
//                throw new InvalidOperationException("SMTP port is invalid.");

//            // إنشاء الـ SmtpClient
//            using var smtpClient = new SmtpClient(host)
//            {
//                Port = port,
//                Credentials = new NetworkCredential(username, password),
//                EnableSsl = true
//            };

//            var mailMessage = new MailMessage
//            {
//                From = new MailAddress(fromAddress),
//                Subject = subject,
//                Body = body,
//                IsBodyHtml = true
//            };

//            mailMessage.To.Add(toEmail);

//            // إضافة المرفق
//            using var ms = new MemoryStream(attachmentBytes);
//            mailMessage.Attachments.Add(new Attachment(ms, fileName,
//                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

//            // إرسال الرسالة
//            await smtpClient.SendMailAsync(mailMessage);

//        }

//        //    public async Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName)
//        //{
//        //    string? host = _config["Email:Smtp:Host"];
//        //    string? portString = _config["Email:Smtp:Port"];
//        //    string? username = _config["Email:Smtp:Username"];
//        //    string? password = _config["Email:Smtp:Password"];
//        //    string? fromAddress = _config["Email:Smtp:From"] ?? username;

//        //    if (string.IsNullOrWhiteSpace(fromAddress))
//        //        throw new InvalidOperationException("SMTP 'From' address is missing or invalid.");

//        //    if (!int.TryParse(portString, out int port))
//        //        throw new InvalidOperationException("SMTP port is invalid.");

//        //    using var smtpClient = new SmtpClient(host)
//        //    {
//        //        Port = port,
//        //        Credentials = new NetworkCredential(username, password),
//        //        EnableSsl = true
//        //    };

//        //    var mailMessage = new MailMessage
//        //    {
//        //        From = new MailAddress(fromAddress),
//        //        Subject = subject,
//        //        Body = body,
//        //        IsBodyHtml = true
//        //    };
//        //    mailMessage.To.Add(toEmail);

//        //    // إضافة المرفق
//        //    using var ms = new MemoryStream(attachmentBytes);
//        //    mailMessage.Attachments.Add(new Attachment(ms, fileName,
//        //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

//        //    await smtpClient.SendMailAsync(mailMessage);
//        //}



//    }
//}


using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace SmartPerformanceAPI.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendEmailAsync(object email, string subject, string body); // للـ overload (إذا تحتاجه)
        Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        // إرسال إيميل عادي
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpClient = CreateSmtpClient(out string fromAddress);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }

        // للإيفاء بالـ interface (يمكن حذفه إذا لم تحتاجه)
        public Task SendEmailAsync(object email, string subject, string body)
        {
            throw new NotImplementedException();
        }

        // إرسال إيميل مع مرفق
        public async Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName)
        {
            var smtpClient = CreateSmtpClient(out string fromAddress);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromAddress),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            // إضافة المرفق
            using var ms = new MemoryStream(attachmentBytes);
            mailMessage.Attachments.Add(new Attachment(ms, fileName, "application/octet-stream"));

            await smtpClient.SendMailAsync(mailMessage);
        }

        // دالة مساعدة لإنشاء SmtpClient مع التحقق من الإعدادات
        private SmtpClient CreateSmtpClient(out string fromAddress)
        {
            string? host = _config["Email:Smtp:Host"];
            string? portString = _config["Email:Smtp:Port"];
            string? username = _config["Email:Smtp:Username"];
            string? password = _config["Email:Smtp:Password"];
            //fromAddress = _config["Email:Smtp:From"] ?? username;
            fromAddress = (_config["Email:Smtp:From"] ?? username)!;


            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(portString) ||
                string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fromAddress))
            {
                throw new InvalidOperationException("SMTP configuration is missing or invalid.");
            }

            if (!int.TryParse(portString, out int port))
                throw new InvalidOperationException("SMTP port is invalid.");

            var smtpClient = new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            return smtpClient;
        }




    }
}


