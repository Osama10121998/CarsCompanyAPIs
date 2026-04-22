public class InvoiceDetailResponseDTO
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public string CarModel { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}