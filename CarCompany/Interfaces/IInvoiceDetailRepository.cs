using CarsCompany.Domain.Entities;

namespace CarsCompany.Domain.Interfaces
{
    public interface IInvoiceDetailRepository
    {
        Task<IEnumerable<InvoiceDetail>> GetDetailsByInvoiceIdAsync(int invoiceId);
        Task<InvoiceDetail> GetByIdAsync(int id);
        Task AddAsync(InvoiceDetail detail);
        void UpdateData(InvoiceDetail detail);
        void DeleteData(InvoiceDetail detail);
        Task<bool> SaveChangesAsync();
    }
}