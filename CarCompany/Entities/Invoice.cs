using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarsCompany.Domain.Entities
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; }
        [Column]
        public decimal SubTotal { get; set; }
        [Column]
        public decimal Tax { get; set; }
        [Column]
        public decimal Discount { get; set; }
        [Column]
        public decimal Total { get; set; }
        public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; }
    }
}