using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SephoraCosmetics.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Categorie")]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}