using System.Net;
using System.Net.Mail;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public void SendEmail(string to, string subject, string body)
{
    var email = _config["EmailSettings:Email"] 
        ?? throw new Exception("Email not configured");

    var password = _config["EmailSettings:Password"] 
        ?? throw new Exception("Password not configured");

    var smtp = new SmtpClient("smtp.gmail.com", 587)
    {
        Credentials = new NetworkCredential(email, password),
        EnableSsl = true
    };

    var message = new MailMessage(email, to, subject, body)
    {
        IsBodyHtml = true
    };

    smtp.Send(message);
}
}