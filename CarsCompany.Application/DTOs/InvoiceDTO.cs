namespace CarsCompany.Application.DTOs
{
    public class InvoiceResponseDTO
    {
        public int Id { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public List<InvoiceDetailResponseDTO> Details { get; set; }
    }
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Data { get; set; } 
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }


}