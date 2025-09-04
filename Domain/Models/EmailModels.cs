namespace Domain.Models;

public class EmailContent
{
    public string? PersonName { get; set; }
    public string? PartnerName { get; set; }
    public string? EventLocation { get; set; }
    public DateTime? EventDate { get; set; }
    public string? EventTime { get; set; }
    public string? AdditionalMessage { get; set; }
    public string? RSVPURL { get; set; }
    public Dictionary<string, string> CustomFields { get; set; } = new();

    // Computed properties
    public string EventDateFormatted => EventDate?.ToString("dddd, dd MMMM yyyy") ?? "";
    public string FullEventDateTime => EventDate.HasValue && !string.IsNullOrEmpty(EventTime)
        ? $"{EventDateFormatted} a las {EventTime}"
        : EventDateFormatted;
}

public class EmailRecipient
{
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public EmailContent? PersonalizedContent { get; set; }
}

public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool EnableSsl { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
