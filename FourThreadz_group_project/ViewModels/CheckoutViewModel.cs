using System.ComponentModel.DataAnnotations;
using FourThreadz_group_project.Models;

namespace FourThreadz_group_project.ViewModels
{
    /// <summary>
    /// View model for checkout process
    /// </summary>
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(200, ErrorMessage = "Shipping address cannot be longer than 200 characters.")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "City cannot be longer than 50 characters.")]
        [Display(Name = "City")]
        public string ShipCity { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "State cannot be longer than 50 characters.")]
        [Display(Name = "State")]
        public string ShipState { get; set; } = string.Empty;

        [Required]
        [StringLength(10, ErrorMessage = "Zip code cannot be longer than 10 characters.")]
        [Display(Name = "Zip Code")]
        public string ShipZip { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Country cannot be longer than 50 characters.")]
        [Display(Name = "Country")]
        public string ShipCountry { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "Payment method cannot be longer than 50 characters.")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Credit Card";

        public List<Cart> CartItems { get; set; } = new List<Cart>();
        public decimal TotalAmount { get; set; }
    }
} 