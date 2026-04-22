using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CarsCompany.Domain.Entities
{
    public class Car
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(25)]
        public string  Model { get; set; }
        [Required]
        public int Year { get; set; }
        public string? Color { get; set; }
        [Required]
        [Column]
        public string Type { get; set; }
        [Required]
        [Column]
        public decimal Price { get; set; }



    }
}
