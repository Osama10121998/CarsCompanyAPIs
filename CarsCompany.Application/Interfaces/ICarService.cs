using CarsCompany.Application.DTOs;
using CarsCompany.Domain.Entities;
namespace CarsCompany.Application.Interfaces
{
    public interface ICarService
    {
        Task<CarsCompanyApiResponse.Response<string>> AddCarAsync(CarsCompanyApiRequest request);
        Task<CarsCompanyApiResponse.Response<CarListContainer>> GetAllCarsAsync(int pageNumber, int pageSize);        
        Task<CarsCompanyApiResponse.Response<string>> UpdateCarAsync(int id, CarsCompanyApiRequest request);
        Task<CarsCompanyApiResponse.Response<string>> DeleteCarAsync(int id);
        Task<CarsCompanyApiResponse.Response<CarDTO>> GetCarByIdAsync(int id);
    }
}