using CarsCompany.Application.DTOs;
using CarsCompany.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarsCompany.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsCompanyController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsCompanyController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet("GetAllCars")]
        public async Task<IActionResult> GetAllCar([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _carService.GetAllCarsAsync(pageNumber, pageSize);
            return Ok(response);
        }


        [HttpGet("GetByIdCar/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _carService.GetCarByIdAsync(id);
            if (response.Result.ErrNo == 404) return NotFound(response);
            return Ok(response);
        }


        [HttpPost("AddCar")]
        public async Task<IActionResult> Add([FromBody] CarsCompanyApiRequest request)
        {
            var response = await _carService.AddCarAsync(request);
            if (response.Result.ErrNo == 0)
            {
                return StatusCode(201, response);
            }
            return BadRequest(response);
        }



        [HttpPut("EditCar/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CarsCompanyApiRequest request)
        {
            var response = await _carService.UpdateCarAsync(id, request);
            if (response.Result.ErrNo == 404) return NotFound(response);
            return Ok(response);
        }



        [HttpDelete("DeleteCar/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _carService.DeleteCarAsync(id);
            if (response.Result.ErrNo == 404) return NotFound(response);
            return Ok(response);
        }
    }
}