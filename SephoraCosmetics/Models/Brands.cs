using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SephoraCosmetics.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume Brand")]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}