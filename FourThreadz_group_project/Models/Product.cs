using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Product model for clothing items in the FourThreadz store
    /// </summary>
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Product name cannot be longer than 100 characters.")]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Short description cannot be longer than 200 characters.")]
        [Display(Name = "Short Description")]
        public string ShortDescription { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Long description cannot be longer than 2000 characters.")]
        [Display(Name = "Long Description")]
        public string LongDescription { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [StringLength(500, ErrorMessage = "Image URL cannot be longer than 500 characters.")]
        [Display(Name = "Image URL")]
        public string ImageURL { get; set; } = string.Empty;

        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign key
        [Required]
        [Display(Name = "Category")]
        public int CategoryID { get; set; }

        // Navigation properties
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
} 