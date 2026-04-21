using System.Net;
using System.Net.Mail;
using PaathGridSelfBackend.Interfaces;

namespace PaathGridSelfBackend.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string fullName, string tempPassword, string schoolName)
        {
            var subject = $"Welcome to PaathGrid — {schoolName}";
            var body = $@"
<html><body style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto'>
  <div style='background:#1a5f3f;padding:20px;text-align:center'>
    <h1 style='color:white;margin:0'>PaathGrid</h1>
    <p style='color:#a8d5b5;margin:5px 0'>School Management System</p>
  </div>
  <div style='padding:30px;background:#f9f9f9'>
    <h2 style='color:#1a5f3f'>Welcome, {fullName}!</h2>
    <p>Your account has been created for <strong>{schoolName}</strong>.</p>
    <div style='background:white;border:1px solid #ddd;border-radius:8px;padding:20px;margin:20px 0'>
      <p style='margin:0'><strong>Login Email:</strong> {toEmail}</p>
      <p style='margin:10px 0'><strong>Temporary Password:</strong> 
        <span style='background:#f0f0f0;padding:4px 8px;border-radius:4px;font-family:monospace'>{tempPassword}</span>
      </p>
    </div>
    <p style='color:#e74c3c'>⚠️ You will be required to change your password on first login.</p>
    <div style='text-align:center;margin:25px 0'>
      <a href='#' style='background:#1a5f3f;color:white;padding:12px 30px;text-decoration:none;border-radius:6px;font-weight:bold'>
        Login to PaathGrid
      </a>
    </div>
    <p style='color:#888;font-size:12px'>If you did not expect this email, please contact your school administrator.</p>
  </div>
</body></html>";

            await SendAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink, string schoolName)
        {
            var subject = "PaathGrid — Password Reset Request";
            var body = $@"
<html><body style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto'>
  <div style='background:#1a5f3f;padding:20px;text-align:center'>
    <h1 style='color:white;margin:0'>PaathGrid</h1>
  </div>
  <div style='padding:30px;background:#f9f9f9'>
    <h2 style='color:#1a5f3f'>Password Reset</h2>
    <p>We received a request to reset your password for <strong>{schoolName}</strong>.</p>
    <p>Click the button below to reset it. This link expires in <strong>2 hours</strong>.</p>
    <div style='text-align:center;margin:25px 0'>
      <a href='{resetLink}' style='background:#e74c3c;color:white;padding:12px 30px;text-decoration:none;border-radius:6px;font-weight:bold'>
        Reset Password
      </a>
    </div>
    <p>Or copy this link:<br>
      <a href='{resetLink}' style='color:#1a5f3f;word-break:break-all'>{resetLink}</a>
    </p>
    <p style='color:#888;font-size:12px'>If you did not request this, ignore this email. Your password won't change.</p>
  </div>
</body></html>";

            await SendAsync(toEmail, subject, body);
        }

        private async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var settings = _config.GetSection("EmailSettings");
                var client = new SmtpClient(settings["SmtpHost"])
                {
                    Port = int.Parse(settings["SmtpPort"] ?? "587"),
                    Credentials = new NetworkCredential(settings["SmtpUser"], settings["SmtpPass"]),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network
                };

                var mail = new MailMessage
                {
                    From = new MailAddress(settings["FromEmail"]!, settings["FromName"]),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);

                await client.SendMailAsync(mail);
                _logger.LogInformation("Email sent to {Email}: {Subject}", toEmail, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            }
        }
    }
}
