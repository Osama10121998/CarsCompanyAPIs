
using Microsoft.EntityFrameworkCore;
using CarsCompany.Domain.Entities;
namespace CarsCompany.Infrastructure.Data;

    public class ApplicationDBContext : DbContext
    {
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options ) : base(options) { }
        


     public DbSet<Car> Cars{  get; set; }

    }

