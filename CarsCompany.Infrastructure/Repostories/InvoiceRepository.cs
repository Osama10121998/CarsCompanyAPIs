using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;

namespace CarsCompany.Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly string _connectionString;

        public InvoiceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<(IEnumerable<Invoice> Data, int TotalCount)> GetAllAsync(int pageNumber, int pageSize)
        {
            using var connection = new SqlConnection(_connectionString);

            var invoicesSql = @"
                SELECT Id, InvoiceDate, CustomerName, SubTotal, Tax, Discount, Total
                FROM Invoices
                ORDER BY Id DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(*) FROM Invoices;";

            var parameters = new
            {
                Offset = (pageNumber - 1) * pageSize,
                PageSize = pageSize
            };

            using var multi = await connection.QueryMultipleAsync(invoicesSql, parameters);

            var invoices = (await multi.ReadAsync<Invoice>()).ToList();
            var totalCount = await multi.ReadSingleAsync<int>();

            foreach (var invoice in invoices)
            {
                var detailsSql = @"
                    SELECT d.Id, d.InvoiceId, d.CarId, d.Quantity, d.UnitPrice, d.TotalPrice,
                           c.Id, c.Model, c.Year, c.Color, c.Type, c.Price
                    FROM InvoiceDetails d
                    LEFT JOIN Cars c ON d.CarId = c.Id
                    WHERE d.InvoiceId = @InvoiceId";

                var details = await connection.QueryAsync<InvoiceDetail, Car, InvoiceDetail>(
                    detailsSql,
                    (detail, car) =>
                    {
                        detail.Car = car;
                        return detail;
                    },
                    new { InvoiceId = invoice.Id },
                    splitOn: "Id"
                );

                invoice.InvoiceDetails = details.ToList();
            }

            return (invoices, totalCount);
        }

        public async Task<Invoice> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            var invoiceSql = @"
                SELECT Id, InvoiceDate, CustomerName, SubTotal, Tax, Discount, Total
                FROM Invoices
                WHERE Id = @Id";

            var invoice = await connection.QueryFirstOrDefaultAsync<Invoice>(invoiceSql, new { Id = id });

            if (invoice == null)
                return null;

            var detailsSql = @"
                SELECT d.Id, d.InvoiceId, d.CarId, d.Quantity, d.UnitPrice, d.TotalPrice,
                       c.Id, c.Model, c.Year, c.Color, c.Type, c.Price
                FROM InvoiceDetails d
                LEFT JOIN Cars c ON d.CarId = c.Id
                WHERE d.InvoiceId = @InvoiceId";

            var details = await connection.QueryAsync<InvoiceDetail, Car, InvoiceDetail>(
                detailsSql,
                (detail, car) =>
                {
                    detail.Car = car;
                    return detail;
                },
                new { InvoiceId = id },
                splitOn: "Id"
            );

            invoice.InvoiceDetails = details.ToList();
            return invoice;
        }

        public async Task AddAsync(Invoice invoice)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                const string insertInvoiceSql = @"
                    INSERT INTO Invoices (InvoiceDate, CustomerName, SubTotal, Tax, Discount, Total)
                    VALUES (@InvoiceDate, @CustomerName, @SubTotal, @Tax, @Discount, @Total);
                    SELECT CAST(SCOPE_IDENTITY() as int)";

                var invoiceId = await connection.QuerySingleAsync<int>(insertInvoiceSql, invoice, transaction);

                const string insertDetailSql = @"
                    INSERT INTO InvoiceDetails (InvoiceId, CarId, Quantity, UnitPrice, TotalPrice)
                    VALUES (@InvoiceId, @CarId, @Quantity, @UnitPrice, @TotalPrice)";

                foreach (var detail in invoice.InvoiceDetails)
                {
                    detail.InvoiceId = invoiceId;
                    await connection.ExecuteAsync(insertDetailSql, detail, transaction);
                }

                await transaction.CommitAsync();
                invoice.Id = invoiceId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = @"
                UPDATE Invoices 
                SET CustomerName = @CustomerName, 
                    SubTotal = @SubTotal, 
                    Tax = @Tax, 
                    Discount = @Discount, 
                    Total = @Total
                WHERE Id = @Id";

            await connection.ExecuteAsync(sql, invoice);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = "DELETE FROM Invoices WHERE Id = @Id";

            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}