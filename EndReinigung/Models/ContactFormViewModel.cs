using System.ComponentModel.DataAnnotations;

namespace EndReinigung.Models
{
    public class ContactFormViewModel
    {
        [Required, StringLength(200)]
        public string Name { get; set; } = "";

        [Required, Phone, StringLength(50)]
        public string Phone { get; set; } = "";

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = "";

        [Required, Range(10, 500)]
        public int? Sqm { get; set; }

        [Required, StringLength(300)]
        public string Address { get; set; } = "";

        [StringLength(2000)]
        public string? Message { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
