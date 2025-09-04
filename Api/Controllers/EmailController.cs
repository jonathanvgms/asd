using App.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly NotificationService _notificationService;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        NotificationService notificationService,
        ILogger<EmailController> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Envía invitaciones de boda a múltiples destinatarios
    /// </summary>
    [HttpPost("wedding-invitation")]
    public async Task<IActionResult> SendWeddingInvitation([FromBody] WeddingInvitationDto invitation)
    {
        try
        {
            if (!invitation.Recipients.Any())
            {
                return BadRequest("Debe especificar al menos un destinatario");
            }

            await _notificationService.SendWeddingInvitationAsync(invitation);

            return Ok(new
            {
                message = "Invitaciones enviadas exitosamente",
                recipientCount = invitation.Recipients.Count()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando invitaciones de boda");
            return StatusCode(500, new { error = "Error interno del servidor al enviar invitaciones" });
        }
    }

    /// <summary>
    /// Envía un email personalizado a múltiples destinatarios
    /// </summary>
    [HttpPost("custom")]
    public async Task<IActionResult> SendCustomEmail([FromBody] CustomEmailDto emailDto)
    {
        try
        {
            if (!emailDto.Recipients.Any())
            {
                return BadRequest("Debe especificar al menos un destinatario");
            }

            if (string.IsNullOrEmpty(emailDto.Subject) || string.IsNullOrEmpty(emailDto.Message))
            {
                return BadRequest("El asunto y mensaje son requeridos");
            }

            await _notificationService.SendCustomEmailAsync(emailDto);

            return Ok(new
            {
                message = "Email enviado exitosamente",
                recipientCount = emailDto.Recipients.Count()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email personalizado");
            return StatusCode(500, new { error = "Error interno del servidor al enviar email" });
        }
    }

    /// <summary>
    /// Envía un email de prueba (útil para testing)
    /// </summary>
    [HttpPost("test")]
    public async Task<IActionResult> SendTestEmail([FromBody] EmailTestDto testEmail)
    {
        try
        {
            if (string.IsNullOrEmpty(testEmail.ToEmail))
            {
                return BadRequest("El email de destino es requerido");
            }

            var invitation = new WeddingInvitationDto
            {
                PersonName = testEmail.PersonName,
                PartnerName = testEmail.PartnerName,
                EventLocation = testEmail.EventLocation,
                EventDate = testEmail.EventDate,
                EventTime = testEmail.EventTime,
                Message = testEmail.Message,
                Subject = testEmail.Subject,
                Recipients = new List<InvitationRecipientDto>
                {
                    new InvitationRecipientDto { Email = testEmail.ToEmail }
                }
            };

            await _notificationService.SendWeddingInvitationAsync(invitation);

            return Ok(new
            {
                message = "Email de prueba enviado exitosamente",
                sentTo = testEmail.ToEmail
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email de prueba");
            return StatusCode(500, new { error = "Error interno del servidor al enviar email de prueba" });
        }
    }

    /// <summary>
    /// Obtiene la configuración actual de email (sin credenciales sensibles)
    /// </summary>
    [HttpGet("settings")]
    public IActionResult GetEmailSettings()
    {
        // Solo devolvemos información no sensible para debugging
        return Ok(new
        {
            message = "Servicio de email configurado y disponible",
            timestamp = DateTime.UtcNow
        });
    }
}
