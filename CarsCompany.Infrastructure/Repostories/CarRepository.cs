using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;
using CarsCompany.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace CarsCompany.Infrastructure.Repostories
{
    public class CarRepository : ICarRepository
    {
        private readonly ApplicationDBContext _context;

        public CarRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<(List<Car> Data, int TotalCount)> GetAllAsync(int pageNumber, int pageSize)
        {
            var query = _context.Cars.AsQueryable();
            int totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize) 
                .Take(pageSize)                   
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Car> GetByIdAsync(int id)
            => await _context.Cars.FindAsync(id);

        public async Task AddAsync(Car car)
            =>await _context.Cars.AddAsync(car);

        public void UpdateData(Car car)
            => _context.Cars.Update(car);

        public void DeleteData(Car car)
            => _context.Cars.Remove(car);

        public async Task<bool> SaveChangesAsync()
            => (await _context.SaveChangesAsync()) > 0;









    }
}
