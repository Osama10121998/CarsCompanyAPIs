using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;
using CarsCompany.Domain.Entities;
using CarsCompany.Domain.Interfaces;

namespace CarsCompany.Application.Services
{
    public class InvoiceDetailService : IInvoiceDetailService
    {
        private readonly IInvoiceDetailRepository _invoiceDetailRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICarRepository _carRepository;

        public InvoiceDetailService(
            IInvoiceDetailRepository invoiceDetailRepository,
            IInvoiceRepository invoiceRepository,
            ICarRepository carRepository)
        {
            _invoiceDetailRepository = invoiceDetailRepository;
            _invoiceRepository = invoiceRepository;
            _carRepository = carRepository;
        }
        public async Task<CarsCompanyApiResponse.Response<List<InvoiceDetailResponseDTO>>> GetDetailsByInvoiceIdAsync(int invoiceId)
        {
            var response = new CarsCompanyApiResponse.Response<List<InvoiceDetailResponseDTO>>();
            try
            {
                var invoice = await _invoiceRepository.GetAsync(invoiceId);
                if (invoice == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Invoice not found"
                    };
                    return response;
                }
                var details = await _invoiceDetailRepository.GetDetailsByInvoiceIdAsync(invoiceId);
                response.Data = details.Select(d => new InvoiceDetailResponseDTO
                {
                    Id = d.Id,
                    CarId = d.CarId,
                    CarModel = d.Car?.Model ?? "",
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalPrice = d.TotalPrice
                }).ToList();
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
        public async Task<CarsCompanyApiResponse.Response<InvoiceDetailResponseDTO>> GetDetailByIdAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<InvoiceDetailResponseDTO>();

            try
            {
                var detail = await _invoiceDetailRepository.GetByIdAsync(id);
                if (detail == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Detail not found"
                    };
                    return response;
                }
                response.Data = new InvoiceDetailResponseDTO
                {
                    Id = detail.Id,
                    CarId = detail.CarId,
                    CarModel = detail.Car?.Model ?? "",
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TotalPrice = detail.TotalPrice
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
        public async Task<CarsCompanyApiResponse.Response<string>> AddDetailAsync(InvoiceDetailAddRequest request)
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
                var invoice = await _invoiceRepository.GetAsync(request.Value.InvoiceId);
                if (invoice == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Invoice not found"
                    };
                    return response;
                     }
                var car = await _carRepository.GetByIdAsync(request.Value.CarId);
                if (car == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = $"Car with Id {request.Value.CarId} not found"
                    };
                    return response;
                }
                if (request.Value.Quantity <= 0)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Quantity must be greater than 0"
                    };
                    return response;
                }
                var totalPrice = car.Price * request.Value.Quantity;
                var detail = new InvoiceDetail
                {
                    InvoiceId = request.Value.InvoiceId,
                    CarId = request.Value.CarId,
                    Quantity = request.Value.Quantity,
                    UnitPrice = car.Price,
                    TotalPrice = totalPrice
                };
                await _invoiceDetailRepository.AddAsync(detail);
                await _invoiceDetailRepository.SaveChangesAsync();
                await RecalculateInvoiceTotals(request.Value.InvoiceId);
                response.Data = $"Detail added successfully with Id = {detail.Id}";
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
        public async Task<CarsCompanyApiResponse.Response<string>> UpdateDetailAsync(int id, InvoiceDetailUpdateRequest request)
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
                var existingDetail = await _invoiceDetailRepository.GetByIdAsync(id);
                if (existingDetail == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Detail not found"
                    };
                    return response;
                }
                var car = await _carRepository.GetByIdAsync(request.Value.CarId);
                if (car == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = $"Car with Id {request.Value.CarId} not found"
                    };
                    return response;
                }   
                if (request.Value.Quantity <= 0)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 400,
                        ErrMsg = "Quantity must be greater than 0"
                    };
                    return response;
                }
                var invoiceId = existingDetail.InvoiceId;
                var totalPrice = car.Price * request.Value.Quantity;
                existingDetail.CarId = request.Value.CarId;
                existingDetail.Quantity = request.Value.Quantity;
                existingDetail.UnitPrice = car.Price;
                existingDetail.TotalPrice = totalPrice;
                _invoiceDetailRepository.UpdateData(existingDetail);
                await _invoiceDetailRepository.SaveChangesAsync();
                await RecalculateInvoiceTotals(invoiceId);
                response.Data = "Detail updated successfully";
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
        public async Task<CarsCompanyApiResponse.Response<string>> DeleteDetailAsync(int id)
        {
            var response = new CarsCompanyApiResponse.Response<string>();
            try
            {
                var existingDetail = await _invoiceDetailRepository.GetByIdAsync(id);
                if (existingDetail == null)
                {
                    response.Result = new CarsCompanyApiResponse.ResultStatus
                    {
                        ErrNo = 404,
                        ErrMsg = "Detail not found"
                    };
                    return response;
                }
                var invoiceId = existingDetail.InvoiceId;

                _invoiceDetailRepository.DeleteData(existingDetail);
                await _invoiceDetailRepository.SaveChangesAsync();
                await RecalculateInvoiceTotals(invoiceId);

                response.Data = "Detail deleted successfully";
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
        private async Task RecalculateInvoiceTotals(int invoiceId)
        {
            var details = await _invoiceDetailRepository.GetDetailsByInvoiceIdAsync(invoiceId);
            decimal subTotal = details.Sum(d => d.TotalPrice);
            decimal tax = subTotal * 0.15m; 
            decimal total = subTotal + tax;
            var invoice = await _invoiceRepository.GetAsync(invoiceId);
            if (invoice != null)
            {
                invoice.SubTotal = subTotal;
                invoice.Tax = tax;
                invoice.Total = total;
                await _invoiceRepository.UpdateAsync(invoice);
            }
        }
    }
}