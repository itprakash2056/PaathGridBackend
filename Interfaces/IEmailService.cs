namespace PaathGridSelfBackend.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string resetLink, string schoolName);
        Task SendWelcomeEmailAsync(string toEmail, string fullName, string tempPassword, string schoolName);
    }
}
