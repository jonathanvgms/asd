using System.Net;
using System.Net.Mail;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infra.Services.Email;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly IEmailTemplateService _templateService;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IOptions<EmailSettings> emailSettings,
        IEmailTemplateService templateService,
        ILogger<SmtpEmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _templateService = templateService;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, EmailContent content)
    {
        await SendEmailAsync(new[] { toEmail }, subject, content);
    }

    public async Task SendEmailAsync(IEnumerable<string> toEmails, string subject, EmailContent content)
    {
        try
        {
            var htmlBody = await _templateService.GenerateWeddingInvitationHtmlAsync(content);

            using var client = CreateSmtpClient();
            using var message = CreateMailMessage(toEmails, subject, htmlBody);

            _logger.LogInformation("Enviando email a {Recipients} con asunto: {Subject}",
                string.Join(", ", toEmails), subject);

            await client.SendMailAsync(message);

            _logger.LogInformation("Email enviado exitosamente a {Recipients}",
                string.Join(", ", toEmails));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email a {Recipients}: {Error}",
                string.Join(", ", toEmails), ex.Message);
            throw;
        }
    }

    public async Task SendBulkEmailAsync(IEnumerable<EmailRecipient> recipients, string subject, EmailContent content)
    {
        var tasks = new List<Task>();

        foreach (var recipient in recipients)
        {
            var personalizedContent = recipient.PersonalizedContent ?? content;

            // Si el recipient tiene un nombre, lo usamos
            if (!string.IsNullOrEmpty(recipient.Name) && string.IsNullOrEmpty(personalizedContent.PersonName))
            {
                personalizedContent.PersonName = recipient.Name;
            }

            var task = SendEmailToRecipientAsync(recipient.Email, subject, personalizedContent);
            tasks.Add(task);

            // Para evitar sobrecargar el servidor SMTP, enviamos en lotes
            if (tasks.Count >= 10)
            {
                await Task.WhenAll(tasks);
                tasks.Clear();

                // Pausa pequeña entre lotes
                await Task.Delay(1000);
            }
        }

        // Enviar los emails restantes
        if (tasks.Any())
        {
            await Task.WhenAll(tasks);
        }
    }

    private async Task SendEmailToRecipientAsync(string email, string subject, EmailContent content)
    {
        try
        {
            var htmlBody = await _templateService.GenerateWeddingInvitationHtmlAsync(content);

            using var client = CreateSmtpClient();
            using var message = CreateMailMessage(new[] { email }, subject, htmlBody);

            await client.SendMailAsync(message);

            _logger.LogDebug("Email individual enviado a {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email individual a {Email}: {Error}", email, ex.Message);
            // No relanzamos la excepción para no detener el envío masivo
        }
    }

    private SmtpClient CreateSmtpClient()
    {
        var client = new SmtpClient(_emailSettings.SmtpHost, _emailSettings.SmtpPort)
        {
            EnableSsl = _emailSettings.EnableSsl,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
            Timeout = _emailSettings.TimeoutSeconds * 1000
        };

        return client;
    }

    private MailMessage CreateMailMessage(IEnumerable<string> toEmails, string subject, string htmlBody)
    {
        var message = new MailMessage
        {
            From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        foreach (var email in toEmails)
        {
            if (IsValidEmail(email))
            {
                message.To.Add(email);
            }
            else
            {
                _logger.LogWarning("Email inválido ignorado: {Email}", email);
            }
        }

        if (!message.To.Any())
        {
            throw new ArgumentException("No se proporcionaron emails válidos para el envío");
        }

        return message;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
