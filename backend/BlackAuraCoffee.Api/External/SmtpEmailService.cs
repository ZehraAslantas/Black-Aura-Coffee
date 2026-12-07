using System.Net.Mail;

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
        using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]!));
        await client.SendMailAsync(message);
    }
}