using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Payment model for payment processing
    /// </summary>
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [Required]
        public int OrderID { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Payment method cannot be longer than 50 characters.")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Payment status cannot be longer than 50 characters.")]
        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; } = "Pending";

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Display(Name = "Transaction Date")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Order Order { get; set; } = null!;
    }
} 