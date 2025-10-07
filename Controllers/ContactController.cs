using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IEmailService _emailService;

    public ContactController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send-message")]
    public async Task<IActionResult> SendForm([FromBody] ContactFormDto dto)
    {
        if (dto == null)
            return BadRequest("Invalid request data.");

        var subject = $"New message from {dto.Name}";
        var body = $"<p><b>Email:</b> {dto.Email}</p><p><b>Message:</b> {dto.Message}</p>";

        await _emailService.SendEmailAsync(
            dto.Email,  // البريد الذي تريد إرسال الرسائل إليه
            subject,
            body,
            dto.Email               // البريد الأصلي للرد عليه
        );

        return Ok("Email sent successfully!");
    }
}


public class ContactFormDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }



