using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Order model for customer purchases in the FourThreadz store
    /// </summary>
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(200, ErrorMessage = "Shipping address cannot be longer than 200 characters.")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Ship city cannot be longer than 50 characters.")]
        [Display(Name = "Ship City")]
        public string ShipCity { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Ship state cannot be longer than 50 characters.")]
        [Display(Name = "Ship State")]
        public string ShipState { get; set; } = string.Empty;

        [Required]
        [StringLength(10, ErrorMessage = "Ship zip cannot be longer than 10 characters.")]
        [Display(Name = "Ship Zip")]
        public string ShipZip { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Ship country cannot be longer than 50 characters.")]
        [Display(Name = "Ship Country")]
        public string ShipCountry { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
} 