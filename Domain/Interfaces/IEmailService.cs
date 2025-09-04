using Domain.Models;

namespace Domain.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, EmailContent content);
    Task SendEmailAsync(IEnumerable<string> toEmails, string subject, EmailContent content);
    Task SendBulkEmailAsync(IEnumerable<EmailRecipient> recipients, string subject, EmailContent content);
}

public interface IEmailTemplateService
{
    Task<string> GenerateWeddingInvitationHtmlAsync(EmailContent content);
    Task<string> GenerateWelcomeEmailHtmlAsync(EmailContent content);
    Task<string> GenerateGenericEmailHtmlAsync(EmailContent content);
}
