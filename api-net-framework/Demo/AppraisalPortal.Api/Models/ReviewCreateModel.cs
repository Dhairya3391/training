using System;
using System.ComponentModel.DataAnnotations;

namespace AppraisalPortal.Api
{
    /// <summary>Create-review payload with rating range 1-5.</summary>
    public class ReviewCreateModel
    {
        [Required]
        public string FromUser { get; set; }

        [Required]
        public string ToUser { get; set; }

        [Required]
        public enmReviewDirection Direction { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }

        [Range(typeof(DateTime), "1900-01-01", "2100-12-31")]
        public DateTime Period { get; set; }

        public ReviewCreateModel()
        {
            FromUser = string.Empty;
            ToUser = string.Empty;
        }
    }
}
