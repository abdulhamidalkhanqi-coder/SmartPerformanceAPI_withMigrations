//////using Microsoft.Extensions.Configuration;
//////using System.Net;
//////using System.Net.Http;
//////using System.Net.Mail;

//////public class EmailService : IEmailService
//////{
//////    private readonly IConfiguration _config;

//////    public EmailService(IConfiguration config)
//////    {
//////        _config = config;
//////    }

//////    //public async Task SendEmailAsync(string to, string subject, string body)
//////    //{
//////    //    // Get values safely with null-checks + fallbacks
//////    //    var host = _config["Email:Smtp:Host"]
//////    //               ?? throw new InvalidOperationException("SMTP Host is missing in configuration.");

//////    //    var portString = _config["Email:Smtp:Port"];
//////    //    if (!int.TryParse(portString, out int port))
//////    //    {
//////    //        throw new InvalidOperationException("SMTP Port is missing or invalid in configuration.");
//////    //    }

//////    //    var username = _config["Email:Smtp:Username"]
//////    //                   ?? throw new InvalidOperationException("SMTP Username is missing in configuration.");

//////    //    var password = _config["Email:Smtp:Password"]
//////    //                   ?? throw new InvalidOperationException("SMTP Password is missing in configuration.");

//////    //    var fromAddress = _config["Email:From"]
//////    //                      ?? throw new InvalidOperationException("Email:From is missing in configuration.");

//////    //    var smtpClient = new SmtpClient(host)
//////    //    {
//////    //        Port = port,
//////    //        Credentials = new NetworkCredential(username, password),
//////    //        EnableSsl = true,
//////    //    };

//////    //    var mailMessage = new MailMessage
//////    //    {
//////    //        From = new MailAddress(fromAddress),
//////    //        Subject = subject,
//////    //        Body = body,
//////    //        IsBodyHtml = true,
//////    //    };
//////    //    mailMessage.To.Add(to);

//////    //    await smtpClient.SendMailAsync(mailMessage);
//////    //}
//////    //public async Task SendEmailAsync(string to, string subject, string body)
//////    //{
//////    //    var smtpClient = new SmtpClient(_config["Email:Smtp:Host"])
//////    //    {
//////    //        Port = int.Parse(_config["Email:Smtp:Port"]),
//////    //        Credentials = new NetworkCredential(
//////    //            _config["Email:Smtp:Username"],
//////    //            _config["Email:Smtp:Password"]
//////    //        ),
//////    //        EnableSsl = true,
//////    //    };

//////    //    var mailMessage = new MailMessage(_config["Email:Smtp:Username"], to, subject, body)
//////    //    {
//////    //        IsBodyHtml = true
//////    //    };

//////    //    await smtpClient.SendMailAsync(mailMessage);
//////    //}

//////    //public async Task SendEmailAsync(string to, string subject, string body)
//////    //{
//////    //    string? fromEmail = _config["Email:Smtp:Username"];
//////    //    string? toEmail = to; // or dto.Email if coming from a DTO

//////    //    // Null checks
//////    //    if (string.IsNullOrEmpty(fromEmail))
//////    //        throw new InvalidOperationException("Sender email is not configured.");
//////    //    if (string.IsNullOrEmpty(toEmail))
//////    //        throw new InvalidOperationException("Recipient email is required.");

//////    //    var mailMessage = new MailMessage(fromEmail, toEmail, subject ?? "", body ?? "");

//////    //    var smtpClient = new SmtpClient(_config["Email:Smtp:Host"])
//////    //    {
//////    //        Port = int.TryParse(_config["Email:Smtp:Port"], out int port) ? port : 587,
//////    //        Credentials = new NetworkCredential(fromEmail, _config["Email:Smtp:Password"]),
//////    //        EnableSsl = true,
//////    //    };

//////    //    await smtpClient.SendMailAsync(mailMessage);
//////    //}

//////    public async Task SendEmailAsync(string to, string subject, string body)
//////    {
//////        string fromEmail = _config["Email:Smtp:Username"]
//////            ?? throw new InvalidOperationException("SMTP username missing");
//////        string password = _config["Email:Smtp:Password"]
//////            ?? throw new InvalidOperationException("SMTP password missing");

//////        if (string.IsNullOrEmpty(to))
//////            throw new InvalidOperationException("Recipient email is required");

//////        using var mailMessage = new MailMessage(fromEmail, to, subject ?? "", body ?? "")
//////        {
//////            IsBodyHtml = true
//////        };

//////        if (!int.TryParse(_config["Email:Smtp:Port"], out int port))
//////            port = 587;

//////        using var smtpClient = new SmtpClient(_config["Email:Smtp:Host"])
//////        {
//////            Port = port,
//////            Credentials = new NetworkCredential(fromEmail, password),
//////            EnableSsl = true,
//////            UseDefaultCredentials = false
//////        };

//////        try
//////        {
//////            await smtpClient.SendMailAsync(mailMessage).ConfigureAwait(false);
//////        }
//////        catch (SmtpException ex)
//////        {
//////            Console.WriteLine($"SMTP Error: {ex.Message}");
//////            throw new InvalidOperationException(
//////                "Failed to send email. Check SMTP credentials and server settings.", ex);
//////        }
//////    }
//////}

////using Humanizer;
////using Microsoft.Extensions.Configuration;
////using System.Net;
////using System.Net.Mail;
////using System.Threading.Tasks;

////public class EmailService : IEmailService
////{
////    private readonly IConfiguration _config;

////    public EmailService(IConfiguration config)
////    {
////        _config = config;
////    }

////    public async Task SendEmailAsync(string toEmail, string subject, string body, string? replyToEmail = null)
////    {
////        using (var smtpClient = new SmtpClient(_config["Email:Smtp:Host"]))
////        {
////            smtpClient.Port = _config.GetValue<int>("Email:Smtp:Port");
////            smtpClient.EnableSsl = true;
////            smtpClient.UseDefaultCredentials = false;
////            smtpClient.Credentials = new NetworkCredential(
////                _config["Email:Smtp:Username"],
////                _config["Email:Smtp:Password"]
////            );

////            var mailMessage = new MailMessage
////            {
////                From = new MailAddress(_config["Email:Smtp:Username"]!),
////                Subject = subject,
////                Body = body,
////                IsBodyHtml = true
////            };

////            // إضافة المستقبلين
////            mailMessage.To.Add("receiver@example.com");

////            // إضافة Reply-To (اختياري)
////            if (!string.IsNullOrWhiteSpace(dto.Email))
////            {
////                mailMessage.ReplyToList.Add(new MailAddress(dto.Email));
////            }

////            mailMessage.To.Add(toEmail);

////            // إذا كان هناك بريد للرد عليه
////            if (!string.IsNullOrWhiteSpace(replyToEmail))
////            {
////                mailMessage.ReplyToList.Add(new MailAddress(replyToEmail));
////            }

////            await smtpClient.SendMailAsync(mailMessage);
////        }
////    }

////    public Task SendEmailAsync(string to, string subject, string body)
////    {
////        throw new NotImplementedException();
////    }
////}

//using Microsoft.Extensions.Configuration;
//using System;
//using System.Net;
//using System.Net.Mail;
//using System.Threading.Tasks;

//public class EmailService : IEmailService
//{
//    private readonly IConfiguration _config;

//    public EmailService(IConfiguration config)
//    {
//        _config = config;
//    }

//    public async Task SendEmailAsync(string toEmail, string subject, string body, string? replyToEmail = null)
//    {
//        var host = _config.GetValue<string>("Email:Smtp:Host")
//                   ?? throw new InvalidOperationException("SMTP Host not configured.");
//        var username = _config.GetValue<string>("Email:Smtp:Username")
//                       ?? throw new InvalidOperationException("SMTP Username not configured.");
//        var password = _config.GetValue<string>("Email:Smtp:Password")
//                       ?? throw new InvalidOperationException("SMTP Password not configured.");
//        var port = _config.GetValue<int>("Email:Smtp:Port", 587);

//        using var smtpClient = new SmtpClient(host)
//        {
//            Port = port,
//            EnableSsl = true,
//            UseDefaultCredentials = false,
//            Credentials = new NetworkCredential(username, password)
//        };

//        var mailMessage = new MailMessage
//        {
//            From = new MailAddress(username),
//            Subject = subject,
//            Body = body,
//            IsBodyHtml = true
//        };

//        mailMessage.To.Add(toEmail);

//        if (!string.IsNullOrWhiteSpace(replyToEmail))
//        {
//            mailMessage.ReplyToList.Add(new MailAddress(replyToEmail));
//        }

//        await smtpClient.SendMailAsync(mailMessage);
//    }
//}

using Microsoft.Extensions.Configuration;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    //public async Task SendEmailWithAttachmentAsync(
    //string toEmail,
    //string subject,
    //string body,
    //byte[] attachmentBytes,
    //string fileName)
    //{
    //    var smtpClient = CreateSmtpClient(out string? fromAddress);

    //    using var message = new MailMessage();
    //    message.From = new MailAddress(fromAddress!);
    //    message.To.Add(toEmail);
    //    message.Subject = subject;
    //    message.Body = body;
    //    message.IsBodyHtml = true;

    //    if (attachmentBytes != null && attachmentBytes.Length > 0)
    //    {
    //        var attachment = new Attachment(new MemoryStream(attachmentBytes), fileName);
    //        message.Attachments.Add(attachment);
    //    }

    //    await smtpClient.SendMailAsync(message);
    //}

    //public async Task SendEmailWithAttachmentAsync(
    //string toEmail,
    //string subject,
    //string body,
    //byte[] attachmentBytes,
    //string fileName)
    //{
    //    var smtpClient = new SmtpClient(_config["Email:Smtp:Host"])
    //    {
    //        Port = _config.GetValue<int>("Email:Smtp:Port", 587),
    //        Credentials = new NetworkCredential(_config["Email:Smtp:Username"], _config["Email:Smtp:Password"]),
    //        EnableSsl = true
    //    };

    //    using var message = new MailMessage();
    //    message.From = new MailAddress(_config["Email:Smtp:Username"]!);
    //    message.To.Add(toEmail);
    //    message.Subject = subject;
    //    message.Body = body;
    //    message.IsBodyHtml = true;

    //    if (attachmentBytes != null && attachmentBytes.Length > 0)
    //    {
    //        message.Attachments.Add(new Attachment(new MemoryStream(attachmentBytes), fileName));
    //    }

    //    await smtpClient.SendMailAsync(message);
    //}



    public async Task SendEmailWithAttachmentAsync(
    string toEmail,
    string subject,
    string body,
    byte[] attachmentBytes,
    string fileName)
    {
        var fromEmail = _config.GetValue<string>("Email:Smtp:Username")?.Trim()
                        ?? throw new InvalidOperationException("SMTP Username not configured.");
        var password = _config.GetValue<string>("Email:Smtp:Password")?.Trim()
                       ?? throw new InvalidOperationException("SMTP Password not configured.");
        var host = _config.GetValue<string>("Email:Smtp:Host")?.Trim()
                   ?? throw new InvalidOperationException("SMTP Host not configured.");
        var port = _config.GetValue<int>("Email:Smtp:Port", 587);

        using var smtpClient = new SmtpClient(host)
        {
            Port = port,
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(fromEmail, password)
        };

        using var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mailMessage.To.Add(toEmail);

        if (attachmentBytes != null && attachmentBytes.Length > 0)
        {
            mailMessage.Attachments.Add(new Attachment(new MemoryStream(attachmentBytes), fileName));
        }

        await smtpClient.SendMailAsync(mailMessage);
    }




    //private object CreateSmtpClient(out string? fromAddress)
    //{
    //    throw new NotImplementedException();
    //}

    //public void SendEmail(object email, string subject, string body)
    //{
    //    throw new NotImplementedException();
    //}

    //public async Task SendEmailAsync(string toEmail, string subject, string body, string? replyToEmail = null)
    //{
    //    // تحقق من البريد المرسل (From)
    //    var fromEmail = _config.GetValue<string>("Email:Smtp:Username")?.Trim();
    //    if (string.IsNullOrWhiteSpace(fromEmail))
    //        throw new InvalidOperationException("SMTP Username is not configured or empty.");

    //    // تحقق من البريد المستلم (To)
    //    toEmail = toEmail?.Trim() ?? throw new InvalidOperationException("Receiver email is not configured.");
    //    if (string.IsNullOrWhiteSpace(toEmail))
    //        throw new InvalidOperationException("Receiver email is empty or invalid.");

    //    // إعداد البريد
    //    var mailMessage = new MailMessage
    //    {
    //        From = new MailAddress(fromEmail),
    //        Subject = subject,
    //        Body = body,
    //        IsBodyHtml = true
    //    };

    //    // إضافة المستقبل
    //    mailMessage.To.Add(new MailAddress(toEmail));

    //    // إضافة Reply-To إذا موجود وصالح
    //    if (!string.IsNullOrWhiteSpace(replyToEmail))
    //    {
    //        var replyEmailTrimmed = replyToEmail.Trim();
    //        try
    //        {
    //            mailMessage.ReplyToList.Add(new MailAddress(replyEmailTrimmed));
    //        }
    //        catch (FormatException)
    //        {
    //            throw new InvalidOperationException($"The provided reply-to email '{replyToEmail}' is not valid.");
    //        }
    //    }

    //    // إعداد SMTP
    //    var host = _config.GetValue<string>("Email:Smtp:Host")?.Trim();
    //    if (string.IsNullOrWhiteSpace(host))
    //        throw new InvalidOperationException("SMTP Host is not configured.");

    //    var password = _config.GetValue<string>("Email:Smtp:Password")?.Trim();
    //    if (string.IsNullOrWhiteSpace(password))
    //        throw new InvalidOperationException("SMTP Password is not configured.");

    //    var port = _config.GetValue<int>("Email:Smtp:Port", 587);

    //    using var smtpClient = new SmtpClient(host)
    //    {
    //        Port = port,
    //        EnableSsl = true,
    //        UseDefaultCredentials = false,
    //        Credentials = new NetworkCredential(fromEmail, password)
    //    };

    //    // إرسال البريد
    //    await smtpClient.SendMailAsync(mailMessage);
    //}


    public async Task SendEmailAsync(string toEmail, string subject, string body, string? replyToEmail = null)
    {
        // Get sender email
        var fromEmail = _config.GetValue<string>("Email:Smtp:Username")?.Trim();
        if (string.IsNullOrWhiteSpace(fromEmail))
            throw new InvalidOperationException("SMTP Username is not configured or empty.");

        // Validate recipient email
        if (string.IsNullOrWhiteSpace(toEmail))
            throw new InvalidOperationException("Receiver email is empty or invalid.");
        toEmail = toEmail.Trim();

        // Prepare MailMessage
        var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail),
            Subject = subject?.Trim() ?? string.Empty,
            Body = body?.Trim() ?? string.Empty,
            IsBodyHtml = true
        };

        mailMessage.To.Add(new MailAddress(toEmail));

        // Add Reply-To if provided
        if (!string.IsNullOrWhiteSpace(replyToEmail))
        {
            try
            {
                mailMessage.ReplyToList.Add(new MailAddress(replyToEmail.Trim()));
            }
            catch (FormatException)
            {
                throw new InvalidOperationException($"The provided reply-to email '{replyToEmail}' is not valid.");
            }
        }

        // SMTP configuration
        var host = _config.GetValue<string>("Email:Smtp:Host")?.Trim();
        if (string.IsNullOrWhiteSpace(host))
            throw new InvalidOperationException("SMTP Host is not configured.");

        var password = _config.GetValue<string>("Email:Smtp:Password")?.Trim();
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("SMTP Password is not configured.");

        var port = _config.GetValue<int>("Email:Smtp:Port", 587);

        using var smtpClient = new SmtpClient(host)
        {
            Port = port,
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(fromEmail, password)
        };

        try
        {
            await smtpClient.SendMailAsync(mailMessage);
        }
        catch (SmtpFailedRecipientsException ex)
        {
            var failed = string.Join(", ", ex.InnerExceptions.Select(e => e.FailedRecipient));
            throw new InvalidOperationException($"Email could not be delivered to the following recipients: {failed}", ex);
        }
        catch (SmtpException ex)
        {
            throw new InvalidOperationException("SMTP error occurred. Check host, port, SSL, and credentials.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Unexpected error occurred while sending email.", ex);
        }
    }

    public void SendEmail(object email, string subject, string body)
    {
        throw new NotImplementedException();
    }

    //public Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName)
    //{
    //    throw new NotImplementedException();
    //}
}










