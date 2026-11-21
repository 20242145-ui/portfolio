
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using portfolio.Models;

namespace portfolio.Services
{
    public class EmailSender
    {
        private readonly EmailSettings _settings;

        public EmailSender(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(string senderEmail, string subject, string message)
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail),
                Subject = subject,
                Body = message,
                IsBodyHtml = false
            };

            mail.To.Add(_settings.ToEmail);
            mail.ReplyToList.Add(new MailAddress(senderEmail));

            using var smtp = new SmtpClient(_settings.SmtpServer, _settings.SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    _settings.FromEmail,
                    _settings.AppPassword)
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
