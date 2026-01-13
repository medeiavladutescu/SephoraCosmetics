using System.ComponentModel.DataAnnotations;

namespace SephoraCosmetics.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume Client")]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Tip de Ten")]
        public string? SkinType { get; set; } 

        public ICollection<Review>? Reviews { get; set; }
    }
}