namespace AppraisalPortal.Api;

/// <summary>Authenticated portal user, loaded from the MySQL portal_users table.</summary>
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public enmEmployeeRole Role { get; set; }
}

/// <summary>Peer/upward/downward review, stored in the MySQL portal_reviews table.</summary>
public class Review
{
    public int Id { get; set; }
    public string FromUser { get; set; } = string.Empty;
    public string ToUser { get; set; } = string.Empty;
    public enmReviewDirection Direction { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime Period { get; set; }
}
