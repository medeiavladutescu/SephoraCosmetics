using System.ComponentModel.DataAnnotations;

namespace SephoraCosmetics.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Range(1, 5)]
        public int RatingValue { get; set; }

        public string? Comment { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }
}