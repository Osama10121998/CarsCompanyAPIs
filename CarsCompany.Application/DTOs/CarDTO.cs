namespace CarsCompany.Application.DTOs
{
    public class CarDTO
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public string Type { get; set; }
    }

    public class CarListContainer
    {
        public List<CarDTO> Cars { get; set; } = new List<CarDTO>();
    }
}