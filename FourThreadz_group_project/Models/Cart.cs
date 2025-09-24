using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Cart model for shopping cart functionality
    /// </summary>
    public class Cart
    {
        [Key]
        public int CartID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [Required]
        public int ProductID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
} 