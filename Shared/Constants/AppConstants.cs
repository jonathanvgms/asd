namespace Shared.Constants;

public static class UserStatus
{
    public const int Inactive = 0;
    public const int Active = 1;
    public const int Suspended = 2;
    public const int PendingVerification = 3;
}

// Alias for compatibility
public static class UserStatuses
{
    public const int Inactive = UserStatus.Inactive;
    public const int Active = UserStatus.Active;
    public const int Suspended = UserStatus.Suspended;
    public const int PendingVerification = UserStatus.PendingVerification;
}

public static class RoleTypes
{
    public const int Guest = 0;
    public const int User = 1;
    public const int Admin = 2;
    public const int SuperAdmin = 3;
    public const int Moderator = 4;
}

public static class AuditActions
{
    public const string Created = "Created";
    public const string Updated = "Updated";
    public const string Deleted = "Deleted";
    public const string LoggedIn = "LoggedIn";
    public const string LoggedOut = "LoggedOut";
}
