using Microsoft.AspNetCore.Mvc;
using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;

namespace CarsCompany.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceDetailsController : ControllerBase
    {
        private readonly IInvoiceDetailService _invoiceDetailService;

        public InvoiceDetailsController(IInvoiceDetailService invoiceDetailService)
        {
            _invoiceDetailService = invoiceDetailService;
        }

        [HttpGet("GetByInvoiceId/{invoiceId}")]
        public async Task<IActionResult> GetDetailsByInvoiceId(int invoiceId)
        {
            var response = await _invoiceDetailService.GetDetailsByInvoiceIdAsync(invoiceId);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }

    
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetDetailById(int id)
        {
            var response = await _invoiceDetailService.GetDetailByIdAsync(id);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }

   
        [HttpPost("AddDetail")]
        public async Task<IActionResult> AddDetail([FromBody] InvoiceDetailAddRequest request)
        {
            var response = await _invoiceDetailService.AddDetailAsync(request);
            if (response.Result.ErrNo == 0)
                return StatusCode(201, response);

            if (response.Result.ErrNo == 404)
                return NotFound(response);

            return BadRequest(response);
        }

    
        [HttpPut("UpdateDetail/{id}")]
        public async Task<IActionResult> UpdateDetail(int id, [FromBody] InvoiceDetailUpdateRequest request)
        {
            var response = await _invoiceDetailService.UpdateDetailAsync(id, request);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }


        [HttpDelete("DeleteDetail/{id}")]
        public async Task<IActionResult> DeleteDetail(int id)
        {
            var response = await _invoiceDetailService.DeleteDetailAsync(id);
            if (response.Result.ErrNo == 404)
                return NotFound(response);
            return Ok(response);
        }
    }
}