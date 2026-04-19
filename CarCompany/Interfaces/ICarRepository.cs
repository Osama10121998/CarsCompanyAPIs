using CarsCompany.Domain.Entities;

namespace CarsCompany.Domain.Interfaces
{
    public interface ICarRepository
    {
        //Task<IEnumerable<Car>> GetAllAsync();
        Task<(List<Car> Data, int TotalCount)> GetAllAsync(int pageNumber, int pageSize);
        Task<Car> GetByIdAsync(int id);
        Task AddAsync(Car car);
        void UpdateData(Car car);
        void DeleteData(Car car);
        Task<bool> SaveChangesAsync();
    }
}