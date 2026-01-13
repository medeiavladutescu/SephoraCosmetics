using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace SephoraCosmetics.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume Produs")]
        public string Name { get; set; }

        [Display(Name = "Preț")]
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal Price { get; set; }

        [Display(Name = "Rating")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Rating { get; set; } 

        [Display(Name = "Număr Recenzii")]
        public int NumberOfReviews { get; set; } 

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Review>? Reviews { get; set; }
    }
}