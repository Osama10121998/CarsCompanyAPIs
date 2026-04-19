using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;
using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
namespace CarsCompany.Application.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IConfiguration _configuration;
        public CarService(ICarRepository carRepository, IConfiguration configuration)
        {
            _carRepository = carRepository;
            _configuration = configuration;
        }

        public async Task<CarsCompanyApiResponse.Response<string>> AddCarAsync(CarsCompanyApiRequest request)
        {
            var response = new CarsCompanyApiResponse.Response<string>();
            var result = new CarsCompanyApiResponse.ResultStatus();
            int minYear = _configuration.GetValue<int>("CarSettings:MinimumYear");
            var allowedTypes = _configuration.GetSection("CarSettings:AllowedTypes").Get<List<string>>();

            try
            {
                if (request.Value.C_MODEL.Length > 25)
                {
                    result.ErrNo = 1;
                    result.ErrMsg = "Model name cannot exceed 25 characters.";
                    response.Result = result;
                    return response;
                }

                if (request.Value.C_YEAR < minYear)
                {
                    result.ErrNo = 2;
                    result.ErrMsg = $"Year must be {minYear} or newer.";
                    response.Result = result;
                    return response;
                }
                if (!allowedTypes.Contains(request.Value.C_TYPE))
                {
                    result.ErrNo = 3;
                    result.ErrMsg = $"Type must be one of: {string.Join(", ", allowedTypes)}";
                    response.Result = result;
                    return response;
                }

                var carEntity = new Car
                {
                    Model = request.Value.C_MODEL,
                    Year = request.Value.C_YEAR,
                    Color = request.Value.C_COLOR,
                    Type = request.Value.C_TYPE
                };

               
                await _carRepository.AddAsync(carEntity);
                await _carRepository.SaveChangesAsync();

              
                result.ErrNo = 0;
                result.ErrMsg = "The operation accomplished successfully.";
                response.Result = result;
                response.Data = "Success";
            }
            catch (Exception ex)
            {
                result.ErrNo = 99;
                result.ErrMsg = "Internal Error: " + ex.Message;
                response.Result = result;
            }

            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<CarListContainer>> GetAllCarsAsync(int pageNumber, int pageSize)
        {
            var response = new CarsCompanyApiResponse.Response<CarListContainer>();
            var result = new CarsCompanyApiResponse.ResultStatus();

            try
            {
                var (carsFromDb,totalCount) = await _carRepository.GetAllAsync( pageNumber,  pageSize);

                var carDtos = carsFromDb.Select(c => new CarDTO
                {
                    Id = c.Id,
                    Model = c.Model,
                    Year = c.Year,
                    Color = c.Color,
                    Type = c.Type
                  }).ToList();

                response.Data = new CarListContainer { Cars = carDtos };
                result.ErrNo = 0;
                result.ErrMsg = "Data retrieved successfully.";
                response.Result = result;
            }
            catch (Exception ex)
            {
                result.ErrNo = 99;
                result.ErrMsg = "Error during retrieval: " + ex.Message;
                response.Result = result;
            }

            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<string>> UpdateCarAsync(int id, CarsCompanyApiRequest request)
        {
            var response = new CarsCompanyApiResponse.Response<string>();
            var result = new CarsCompanyApiResponse.ResultStatus();

            try
            {
                var carEntity = await _carRepository.GetByIdAsync(id);
                if (carEntity == null)
                {
                    result.ErrNo = 404;
                    result.ErrMsg = "Car not found.";
                    response.Result = result;
                    return response;
                }

                carEntity.Model = request.Value.C_MODEL;
                carEntity.Year = request.Value.C_YEAR;
                carEntity.Color = request.Value.C_COLOR;
                carEntity.Type = request.Value.C_TYPE;

                _carRepository.UpdateData(carEntity);
                await _carRepository.SaveChangesAsync();

                result.ErrNo = 0;
                result.ErrMsg = "Updated successfully.";
                response.Result = result;
            }
            catch (Exception ex)
            {
                result.ErrNo = 99;
                result.ErrMsg = "Update failed: " + ex.Message;
                response.Result = result;
            }
            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<string>> DeleteCarAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<string>();
            var result = new CarsCompanyApiResponse.ResultStatus();

            try
            {
                var carEntity = await _carRepository.GetByIdAsync(id);
                if (carEntity == null)
                {
                    result.ErrNo = 404;
                    result.ErrMsg = "Car not found.";
                    response.Result = result;
                    return response;
                }

                _carRepository.DeleteData(carEntity);
                await _carRepository.SaveChangesAsync();

                result.ErrNo = 0;
                result.ErrMsg = "Deleted successfully.";
                response.Result = result;
            }
            catch (Exception ex)
            {
                result.ErrNo = 99;
                result.ErrMsg = "Delete failed: " + ex.Message;
                response.Result = result;
            }
            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<CarDTO>> GetCarByIdAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<CarDTO>();
            var result = new CarsCompanyApiResponse.ResultStatus();

            try
            {
                var carEntity = await _carRepository.GetByIdAsync(id);

               
                if (carEntity == null)
                {
                    result.ErrNo = 404;
                    result.ErrMsg = "Car not found.";
                    response.Result = result;
                    return response;
                }

           
                var carDto = new CarDTO
                {
                    Id = carEntity.Id,
                    Model = carEntity.Model,
                    Year = carEntity.Year,
                    Color = carEntity.Color,
                    Type = carEntity.Type
                };

             
                response.Data = carDto;
                result.ErrNo = 0;
                result.ErrMsg = "Success";
                response.Result = result;
            }
            catch (Exception ex)
            {
                result.ErrNo = 99;
                result.ErrMsg = "Error: " + ex.Message;
                response.Result = result;
            }

            return response;
        }

    }
}