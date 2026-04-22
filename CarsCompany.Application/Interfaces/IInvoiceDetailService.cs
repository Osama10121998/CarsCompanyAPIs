using CarsCompany.Application.DTOs;
using CarsCompany.Domain.Entities;

namespace CarsCompany.Application.Interfaces
{
    public interface IInvoiceDetailService
    {
        Task<CarsCompanyApiResponse.Response<List<InvoiceDetailResponseDTO>>> GetDetailsByInvoiceIdAsync(int invoiceId);
        Task<CarsCompanyApiResponse.Response<InvoiceDetailResponseDTO>> GetDetailByIdAsync(int id);
        Task<CarsCompanyApiResponse.Response<string>> AddDetailAsync(InvoiceDetailAddRequest request);
        Task<CarsCompanyApiResponse.Response<string>> UpdateDetailAsync(int id, InvoiceDetailUpdateRequest request);
        Task<CarsCompanyApiResponse.Response<string>> DeleteDetailAsync(int id);
    }
}