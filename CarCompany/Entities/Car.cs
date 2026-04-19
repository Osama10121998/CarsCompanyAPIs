using System.ComponentModel.DataAnnotations;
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
        public string Type { get; set; }



    }
}
