using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using OptionsPatternExample.Models;
using System.Net.Mail;
using System.Net;
using System.Runtime.CompilerServices;

namespace OptionsPatternExample.Service
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> options) 
        { 
            _emailSettings = options.Value;
        }
        public void SendEmail(string to, string subject, string body)
        {
            using(var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.Port))
            {
                client.Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password);
                client.EnableSsl = _emailSettings.EnableSsl;
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);
                client.Send(mailMessage);
            }
        }
    }
}
