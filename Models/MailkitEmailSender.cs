using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace IdentityAppUygulama.Models
{
    public class MailKitEmailSender : IEmailSender
    {

        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;

        public MailKitEmailSender(string host, int port, string username, string password)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _port = port;
            _username = username ?? throw new ArgumentNullException(nameof(username));
            _password = password ?? throw new ArgumentNullException(nameof(password));
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var mimeMessage = new MimeMessage();

            // Gönderici mail adresi -> kendi Gmail adresin
            mimeMessage.From.Add(new MailboxAddress("IdentityAppUygulama", "hanifeecobann@gmail.com"));

            // Alıcı
            mimeMessage.To.Add(MailboxAddress.Parse(email));

            // Konu
            mimeMessage.Subject = subject;

            // Gövde
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = message
            };
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                // 587 portu STARTTLS ile çalışıyor
                await client.ConnectAsync(_host, _port, SecureSocketOptions.StartTls);

                // SMTP kimlik doğrulama -> Brevo kullanıcı adı & şifresi
                await client.AuthenticateAsync(_username, _password);

                await client.SendAsync(mimeMessage);
            }
            catch (Exception ex)
            {
                throw new Exception($"Mail gönderim hatası: {ex.Message}", ex);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
