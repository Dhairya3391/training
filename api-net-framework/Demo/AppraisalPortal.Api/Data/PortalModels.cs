using System;

namespace AppraisalPortal.Api
{
    /// <summary>Authenticated portal user, loaded from the MySQL portal_users table.</summary>
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string PasswordHash { get; set; }
        public enmEmployeeRole Role { get; set; }

        public AppUser()
        {
            Username = string.Empty;
            DisplayName = string.Empty;
            PasswordHash = string.Empty;
        }
    }

    /// <summary>Peer/upward/downward review, stored in the MySQL portal_reviews table.</summary>
    public class Review
    {
        public int Id { get; set; }
        public string FromUser { get; set; }
        public string ToUser { get; set; }
        public enmReviewDirection Direction { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime Period { get; set; }

        public Review()
        {
            FromUser = string.Empty;
            ToUser = string.Empty;
        }
    }
}
