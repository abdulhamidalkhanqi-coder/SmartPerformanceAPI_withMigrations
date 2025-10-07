using System.Threading.Tasks;
using System;

public interface IEmailService
{
    void SendEmail(object email, string subject, string body);
    Task SendEmailAsync(string toEmail, string subject, string body, string? replyToEmail = null);
    //Task SendEmailWithAttachmentAsync(string email, string subject, string body, byte[] fileBytes, string v);
    Task SendEmailWithAttachmentAsync(string toEmail, string subject, string body, byte[] attachmentBytes, string fileName);

    public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);

    // هذا الجديد
    Task SendEmailWithAttachmentAsync(
        string toEmail,
        string subject,
        string body,
        byte[] attachmentBytes,
        string fileName);
}

}


