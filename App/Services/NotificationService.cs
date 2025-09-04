using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;
using Shared.DTOs;

namespace App.Services;

public class NotificationService
{
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IEmailService emailService,
        ILogger<NotificationService> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SendWeddingInvitationAsync(WeddingInvitationDto invitation)
    {
        try
        {
            _logger.LogInformation("Enviando invitación de boda para {CoupleName} a {RecipientCount} destinatarios",
                $"{invitation.PersonName} & {invitation.PartnerName}", invitation.Recipients.Count());

            var content = new EmailContent
            {
                PersonName = invitation.PersonName,
                PartnerName = invitation.PartnerName,
                EventLocation = invitation.EventLocation,
                EventDate = invitation.EventDate,
                EventTime = invitation.EventTime,
                AdditionalMessage = invitation.Message,
                RSVPURL = invitation.RSVPUrl
            };

            var recipients = invitation.Recipients.Select(r => new EmailRecipient
            {
                Email = r.Email,
                Name = r.Name,
                PersonalizedContent = string.IsNullOrEmpty(r.PersonalMessage) ? null : new EmailContent
                {
                    PersonName = invitation.PersonName,
                    PartnerName = invitation.PartnerName,
                    EventLocation = invitation.EventLocation,
                    EventDate = invitation.EventDate,
                    EventTime = invitation.EventTime,
                    AdditionalMessage = r.PersonalMessage,
                    RSVPURL = invitation.RSVPUrl
                }
            });

            await _emailService.SendBulkEmailAsync(recipients, invitation.Subject, content);

            _logger.LogInformation("Invitaciones de boda enviadas exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando invitaciones de boda: {Error}", ex.Message);
            throw;
        }
    }

    public async Task SendWelcomeEmailAsync(string email, string userName)
    {
        try
        {
            var content = new EmailContent
            {
                PersonName = userName,
                AdditionalMessage = "Esperamos que disfrutes de nuestra plataforma y puedas crear la lista de bodas perfecta."
            };

            await _emailService.SendEmailAsync(email, "¡Bienvenido a Lista de Bodas!", content);

            _logger.LogInformation("Email de bienvenida enviado a {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email de bienvenida a {Email}: {Error}", email, ex.Message);
            throw;
        }
    }

    public async Task SendCustomEmailAsync(CustomEmailDto emailDto)
    {
        try
        {
            var content = new EmailContent
            {
                AdditionalMessage = emailDto.Message
            };

            await _emailService.SendEmailAsync(emailDto.Recipients, emailDto.Subject, content);

            _logger.LogInformation("Email personalizado enviado a {RecipientCount} destinatarios",
                emailDto.Recipients.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email personalizado: {Error}", ex.Message);
            throw;
        }
    }
}
