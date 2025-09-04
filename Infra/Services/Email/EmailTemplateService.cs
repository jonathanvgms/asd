using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Infra.Services.Email;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly ILogger<EmailTemplateService> _logger;

    public EmailTemplateService(ILogger<EmailTemplateService> logger)
    {
        _logger = logger;
    }

    public Task<string> GenerateWeddingInvitationHtmlAsync(EmailContent content)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Invitación de Boda</title>
    <style>
        body {{ font-family: 'Georgia', serif; margin: 0; padding: 20px; background-color: #f9f9f9; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 40px 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 2.5em; font-weight: normal; }}
        .content {{ padding: 40px 30px; }}
        .names {{ font-size: 2em; color: #333; text-align: center; margin: 20px 0; font-weight: 300; }}
        .event-details {{ background: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .detail-item {{ margin: 10px 0; font-size: 1.1em; }}
        .detail-label {{ font-weight: bold; color: #555; }}
        .message {{ font-style: italic; margin: 20px 0; line-height: 1.6; color: #666; }}
        .rsvp {{ text-align: center; margin: 30px 0; }}
        .rsvp-button {{ display: inline-block; background: #667eea; color: white; padding: 15px 30px; text-decoration: none; border-radius: 25px; font-weight: bold; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 0.9em; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>¡Nos Casamos!</h1>
        </div>
        <div class='content'>
            <div class='names'>
                {content.PersonName} & {content.PartnerName}
            </div>
            
            <div class='event-details'>
                <div class='detail-item'>
                    <span class='detail-label'>📅 Fecha:</span> {content.FullEventDateTime}
                </div>
                <div class='detail-item'>
                    <span class='detail-label'>📍 Lugar:</span> {content.EventLocation}
                </div>
            </div>

            {(string.IsNullOrEmpty(content.AdditionalMessage) ? "" : $@"
            <div class='message'>
                ""{content.AdditionalMessage}""
            </div>")}

            {(string.IsNullOrEmpty(content.RSVPURL) ? "" : $@"
            <div class='rsvp'>
                <a href='{content.RSVPURL}' class='rsvp-button'>Confirmar Asistencia</a>
            </div>")}
        </div>
        <div class='footer'>
            Con amor,<br>
            {content.PersonName} & {content.PartnerName}
        </div>
    </div>
</body>
</html>";

        return Task.FromResult(html);
    }

    public Task<string> GenerateWelcomeEmailHtmlAsync(EmailContent content)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>¡Bienvenido!</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; overflow: hidden; }}
        .header {{ background: #4CAF50; color: white; padding: 30px; text-align: center; }}
        .content {{ padding: 30px; }}
        .button {{ display: inline-block; background: #4CAF50; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>¡Bienvenido a Lista de Bodas!</h1>
        </div>
        <div class='content'>
            <p>Hola {content.PersonName ?? "Usuario"},</p>
            <p>¡Gracias por registrarte en nuestra plataforma de Lista de Bodas!</p>
            <p>Ahora puedes crear y gestionar tu lista de bodas de manera fácil y eficiente.</p>
            {(string.IsNullOrEmpty(content.AdditionalMessage) ? "" : $"<p>{content.AdditionalMessage}</p>")}
        </div>
    </div>
</body>
</html>";

        return Task.FromResult(html);
    }

    public Task<string> GenerateGenericEmailHtmlAsync(EmailContent content)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Notificación</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f9f9f9; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; border-radius: 8px; padding: 30px; }}
        .content {{ line-height: 1.6; color: #333; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='content'>
            <p>Hola {content.PersonName ?? "Usuario"},</p>
            <p>{content.AdditionalMessage ?? "Tienes una nueva notificación."}</p>
        </div>
    </div>
</body>
</html>";

        return Task.FromResult(html);
    }
}
