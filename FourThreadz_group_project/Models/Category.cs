using System.ComponentModel.DataAnnotations;

namespace FourThreadz_group_project.Models
{
    /// <summary>
    /// Category model for organizing products (Men, Women, Children, etc.)
    /// </summary>
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Category name cannot be longer than 50 characters.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
} 