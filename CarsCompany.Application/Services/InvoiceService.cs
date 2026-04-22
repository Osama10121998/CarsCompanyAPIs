using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;
using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;

namespace CarsCompany.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICarRepository _carRepository;
        public InvoiceService(IInvoiceRepository invoiceRepository, ICarRepository carRepository)
        {
            _invoiceRepository = invoiceRepository;
            _carRepository = carRepository;
        }
        public async Task<CarsCompanyApiResponse.Response<PaginatedResult<InvoiceResponseDTO>>> GetAllInvoicesAsync(int pageNumber, int pageSize)
        {
            var response = new CarsCompanyApiResponse.Response<PaginatedResult<InvoiceResponseDTO>>();

            try
            {
                var (invoices, totalCount) = await _invoiceRepository.GetAllAsync(pageNumber, pageSize);

                var invoiceDTOs = invoices.Select(i => new InvoiceResponseDTO
                {
                    Id = i.Id,
                    InvoiceDate = i.InvoiceDate,
                    CustomerName = i.CustomerName,
                    SubTotal = i.SubTotal,
                    Tax = i.Tax,
                    Discount = i.Discount,
                    Total = i.Total,
                    Details = i.InvoiceDetails?.Select(d => new InvoiceDetailResponseDTO
                    {
                        Id = d.Id,
                        CarId = d.CarId,
                        CarModel = d.Car?.Model ?? "",
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        TotalPrice = d.TotalPrice
                    }).ToList() ?? new List<InvoiceDetailResponseDTO>()
                }).ToList();
                response.Data = new PaginatedResult<InvoiceResponseDTO>
                {
                    Data = invoiceDTOs,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 0,
                    ErrMsg = "Success"
                };
            }
            catch (Exception ex)
            {
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 99,
                    ErrMsg = ex.Message
                };
            }

            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<InvoiceResponseDTO>> GetInvoiceByIdAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<InvoiceResponseDTO>();

            try
            {
                var invoice = await _invoiceRepository.GetAsync(id);

                if (invoice == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Invoice not found"
                    };
                    return response;
                }
                response.Data = new InvoiceResponseDTO
                {
                    Id = invoice.Id,
                    InvoiceDate = invoice.InvoiceDate,
                    CustomerName = invoice.CustomerName,
                    SubTotal = invoice.SubTotal,
                    Tax = invoice.Tax,
                    Discount = invoice.Discount,
                    Total = invoice.Total,
                    Details = invoice.InvoiceDetails?.Select(d => new InvoiceDetailResponseDTO
                    {
                        Id = d.Id,
                        CarId = d.CarId,
                        CarModel = d.Car?.Model ?? "",
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        TotalPrice = d.TotalPrice
                    }).ToList() ?? new List<InvoiceDetailResponseDTO>()
                };

                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 0,
                    ErrMsg = "Success"
                };
            }
            catch (Exception ex)
            {
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 99,
                    ErrMsg = ex.Message
                };
            }

            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<string>> AddInvoiceAsync(InvoiceAddRequest request)
        {
            var response = new CarsCompanyApiResponse.Response<string>();

            try
            {
                if (request.Value == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Invalid request body"
                    };
                    return response;
                }
                if (string.IsNullOrWhiteSpace(request.Value.CustomerName))
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Customer name is required"
                    };
                    return response;
                }
                if (request.Value.Details == null || !request.Value.Details.Any())
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "At least one car is required"
                    };
                    return response;
                }
                decimal subTotal = 0;
                var details = new List<InvoiceDetail>();

                foreach (var item in request.Value.Details)
                {
                    var car = await _carRepository.GetByIdAsync(item.CarId);
                    if (car == null)
                    {
                        response.Result = new CarsCompanyApiResponse.ResultStatus
                        {
                            ErrNo = 404,
                            ErrMsg = $"Car with Id {item.CarId} not found"
                        };
                        return response;
                    }
                    var totalPrice = car.Price * item.Quantity;
                    subTotal += totalPrice;

                    details.Add(new InvoiceDetail
                    {
                        CarId = item.CarId,
                        Quantity = item.Quantity,
                        UnitPrice = car.Price,
                        TotalPrice = totalPrice
                    });
                }
                decimal tax = subTotal * 0.15m;
                decimal discount = 0; 
                decimal total = subTotal + tax - discount;

                var invoice = new Invoice
                {
                    InvoiceDate = DateTime.Now,
                    CustomerName = request.Value.CustomerName,
                    SubTotal = subTotal,
                    Tax = tax,
                    Discount = discount,
                    Total = total,
                    InvoiceDetails = details
                };

                await _invoiceRepository.AddAsync(invoice);

                response.Data = $"Invoice added successfully with Id = {invoice.Id}";
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 0,
                    ErrMsg = "Success"
                };
            }
            catch (Exception ex)
            {
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 99,
                    ErrMsg = ex.Message
                };
            }

            return response;
        }
        public async Task<CarsCompanyApiResponse.Response<string>> UpdateInvoiceAsync(InvoiceUpdateRequest request)
        {
            var response = new CarsCompanyApiResponse.Response<string>();

            try
            {
                if (request.Value == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Invalid request body"
                    };
                    return response;
                }

                var existingInvoice = await _invoiceRepository.GetAsync(request.Value.Id);
                if (existingInvoice == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Invoice not found"
                    };
                    return response;
                }

                if (string.IsNullOrWhiteSpace(request.Value.CustomerName))
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Customer name is required"
                    };
                    return response;
                }        
                decimal subTotal = 0;
                foreach (var item in request.Value.Details)
                {
                    var car = await _carRepository.GetByIdAsync(item.CarId);
                    if (car == null)
                    {
                        response.Result = new CarsCompanyApiResponse.ResultStatus
                        {
                            ErrNo = 404,
                            ErrMsg = $"Car with Id {item.CarId} not found"
                        };
                        return response;
                    }
                    subTotal += car.Price * item.Quantity;
                }

                decimal tax = subTotal * 0.15m;
                decimal total = subTotal + tax;

                existingInvoice.CustomerName = request.Value.CustomerName;
                existingInvoice.SubTotal = subTotal;
                existingInvoice.Tax = tax;
                existingInvoice.Total = total;

                await _invoiceRepository.UpdateAsync(existingInvoice);

                response.Data = "Invoice updated successfully";
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 0,
                    ErrMsg = "Success"
                };
            }
            catch (Exception ex)
            {
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 99,
                    ErrMsg = ex.Message
                };
            }

            return response;
        }

        public async Task<CarsCompanyApiResponse.Response<string>> DeleteInvoiceAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<string>();

            try
            {
                var existingInvoice = await _invoiceRepository.GetAsync(id);
                if (existingInvoice == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Invoice not found"
                    };
                    return response;
                }

                await _invoiceRepository.DeleteAsync(id);

                response.Data = "Invoice deleted successfully";
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 0,
                    ErrMsg = "Success"
                };
            }
            catch (Exception ex)
            {
                response.Result = new CarsCompanyApiResponse.ResultStatus
                {
                    ErrNo = 99,
                    ErrMsg = ex.Message
                };
            }

            return response;
        }
    }
}