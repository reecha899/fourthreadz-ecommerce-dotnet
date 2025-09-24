using System.ComponentModel.DataAnnotations;

namespace FourThreadz_group_project.ViewModels
{
    /// <summary>
    /// View model for contact form
    /// </summary>
    public class ContactViewModel
    {
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(200, ErrorMessage = "Subject cannot be longer than 200 characters.")]
        [Display(Name = "Subject")]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, ErrorMessage = "Message cannot be longer than 1000 characters.")]
        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;
    }
} 