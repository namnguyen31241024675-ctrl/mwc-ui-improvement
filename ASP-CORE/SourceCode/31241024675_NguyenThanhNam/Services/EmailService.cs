using System.Net;
using System.Net.Mail;

namespace _31241024675_NguyenThanhNam.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(
        string recipient,
        string subject,
        string body)
    {
        var email = _configuration["EmailSettings:Email"];
        var password = _configuration["EmailSettings:AppPassword"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Chưa cấu hình Gmail và mật khẩu ứng dụng.");
        }

        using var message = new MailMessage();
        message.From = new MailAddress(email, "Nam Movie Store");
        message.To.Add(recipient);
        message.Subject = subject;
        message.Body = body;
        message.IsBodyHtml = false;

        using var client = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(email, password)
        };

        await client.SendMailAsync(message);
    }
}