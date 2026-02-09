using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

public class EMailSender
{
    private readonly IConfiguration _config;

    public EMailSender(IConfiguration config)
    {
        _config = config;
    }

    public async Task<bool> SendMailAsync(string to, string subject, string body)
    {
        try
        {
            var host = _config["EmailSettings:Host"];
            var port = int.Parse(_config["EmailSettings:Port"]);
            var from = _config["EmailSettings:From"];
            var userName = _config["EmailSettings:UserName"];
            var password = _config["EmailSettings:Password"];

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(from));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(userName, password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
        catch (Exception e)
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mail_hata_logu.txt");
            string errorMsg = $"{DateTime.Now} - Hata: {e.Message}\nStack: {e.StackTrace}\n----------------\n";
            File.AppendAllText(logPath, errorMsg);
            return false;
        }
        return true;
    }
}