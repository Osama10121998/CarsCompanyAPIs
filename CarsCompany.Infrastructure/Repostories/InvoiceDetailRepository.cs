using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;
using CarsCompany.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarsCompany.Infrastructure.Repositories
{
    public class InvoiceDetailRepository : IInvoiceDetailRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly string _connectionString;

        public InvoiceDetailRepository(ApplicationDBContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<InvoiceDetail>> GetDetailsByInvoiceIdAsync(int invoiceId)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = @"
                SELECT d.*, c.*
                FROM InvoiceDetails d
                LEFT JOIN Cars c ON d.CarId = c.Id
                WHERE d.InvoiceId = @InvoiceId";

            var details = await connection.QueryAsync<InvoiceDetail, Car, InvoiceDetail>(
                sql,
                (detail, car) =>
                {
                    detail.Car = car;
                    return detail;
                },
                new { InvoiceId = invoiceId },
                splitOn: "Id"
            );

            return details;
        }

        public async Task<InvoiceDetail> GetByIdAsync(int id)
        {
            return await _context.InvoiceDetails
                .Include(d => d.Car)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(InvoiceDetail detail)
        {
            await _context.InvoiceDetails.AddAsync(detail);
        }

        public void UpdateData(InvoiceDetail detail)
        {
            _context.InvoiceDetails.Update(detail);
        }

        public void DeleteData(InvoiceDetail detail)
        {
            _context.InvoiceDetails.Remove(detail);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}