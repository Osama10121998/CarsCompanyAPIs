using CarsCompany.Domain.Entities;

namespace CarsCompany.Domain.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<(IEnumerable<Invoice> Data, int TotalCount)> GetAllAsync(int pageNumber, int pageSize);
        Task<Invoice> GetAsync(int id);
        Task AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
        Task DeleteAsync(int id);
    }
}