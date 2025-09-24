using System.ComponentModel.DataAnnotations;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Review model for product reviews and ratings
    /// </summary>
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [Required]
        public int ProductID { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot be longer than 1000 characters.")]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Review Date")]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
} 