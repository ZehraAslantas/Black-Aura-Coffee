using System.Net.Mail;
using System.Net;
namespace BlackAuraCoffee.Api.External;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var smtp = _configuration.GetSection("Smtp");
        using var message = new MailMessage(smtp["From"]!, to, subject, htmlBody) { IsBodyHtml = true };
        using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]!))
        {
            EnableSsl = smtp.GetValue<bool>("EnableSsl")
        };
        var username = smtp["Username"];
        if (!string.IsNullOrEmpty(username))
            client.Credentials = new NetworkCredential(username, smtp["Password"]);

        await client.SendMailAsync(message);
    }
}