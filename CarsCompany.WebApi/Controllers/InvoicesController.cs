using Microsoft.AspNetCore.Mvc;
using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;

namespace CarsCompany.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

   
        [HttpGet("GetAllInvoices")]
        public async Task<IActionResult> GetAllInvoices([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _invoiceService.GetAllInvoicesAsync(pageNumber, pageSize);
            return Ok(response);
        }

    
        [HttpGet("GetInvoiceById/{id}")]
        public async Task<IActionResult> GetInvoiceById(int id)
        {
            var response = await _invoiceService.GetInvoiceByIdAsync(id);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }

 
        [HttpPost("AddInvoice")]
        public async Task<IActionResult> AddInvoice([FromBody] InvoiceAddRequest request)
        {
            var response = await _invoiceService.AddInvoiceAsync(request);
            if (response.Result.ErrNo == 0)
                return StatusCode(201, response);
            return BadRequest(response);
        }


        [HttpPut("UpdateInvoice/{id}")]
        public async Task<IActionResult> UpdateInvoice(int id, [FromBody] InvoiceUpdateRequest request)
        {
   
            if (request.Value != null)
                request.Value.Id = id;

            var response = await _invoiceService.UpdateInvoiceAsync(request);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }

 
        [HttpDelete("DeleteInvoice/{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var response = await _invoiceService.DeleteInvoiceAsync(id);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }
    }
}