namespace Shared.DTOs;

public class WeddingInvitationDto
{
    public string PersonName { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public string EventLocation { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string EventTime { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? RSVPUrl { get; set; }
    public string Subject { get; set; } = "¡Estás invitado a nuestra boda!";
    public IEnumerable<InvitationRecipientDto> Recipients { get; set; } = new List<InvitationRecipientDto>();
}

public class InvitationRecipientDto
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? PersonalMessage { get; set; }
}

public class CustomEmailDto
{
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public IEnumerable<string> Recipients { get; set; } = new List<string>();
}

public class EmailTestDto
{
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = "Email de Prueba";
    public string PersonName { get; set; } = "Usuario";
    public string PartnerName { get; set; } = "Pareja";
    public string EventLocation { get; set; } = "Iglesia San José";
    public DateTime EventDate { get; set; } = DateTime.Now.AddDays(30);
    public string EventTime { get; set; } = "16:00";
    public string Message { get; set; } = "¡Esperamos verte en nuestro día especial!";
}
