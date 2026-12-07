namespace BlackAuraCoffee.Api.External;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody);
}