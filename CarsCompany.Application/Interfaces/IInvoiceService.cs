using CarsCompany.Application.DTOs;
using CarsCompany.Domain.Entities;

namespace CarsCompany.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<CarsCompanyApiResponse.Response<PaginatedResult<InvoiceResponseDTO>>> GetAllInvoicesAsync(int pageNumber, int pageSize);
        Task<CarsCompanyApiResponse.Response<InvoiceResponseDTO>> GetInvoiceByIdAsync(int id);
        Task<CarsCompanyApiResponse.Response<string>> AddInvoiceAsync(InvoiceAddRequest request);
        Task<CarsCompanyApiResponse.Response<string>> UpdateInvoiceAsync(InvoiceUpdateRequest request);
        Task<CarsCompanyApiResponse.Response<string>> DeleteInvoiceAsync(int id);
    }
}