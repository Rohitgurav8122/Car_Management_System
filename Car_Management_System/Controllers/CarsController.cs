using Car_Management_System.Services;
using Microsoft.AspNetCore.Mvc;
using Car_Management_System.Models;


namespace Car_Management_System.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CarsController : ControllerBase
    {
        private readonly CarService carService;

        public CarsController(CarService carService)
        {
            this.carService = carService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(carService.GetAllCars());


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var car = carService.GetCarById(id);
            if (car == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(car);
            }
        }

        [HttpPost]
        public IActionResult Add(Car car)
        { 
            carService.AddCar(car);
            return CreatedAtAction(nameof(GetById), new { id = car.Id }, car);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Car UpdatedCar)
        {
            if (UpdatedCar == null || id != UpdatedCar.Id)
            {
                return BadRequest("Car ID mismatch");
            }
            var existing = carService.GetCarById(id);
            if (existing == null)
            {
                return NotFound();
            }
            
                carService.UpdateCar(id, UpdatedCar);
                return NoContent();
           
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = carService.GetCarById(id);
            if(existing==null)
                return NotFound();
            carService.DeleteCar(id);
            return NoContent();
        }

        [HttpGet("byYear/{year}")]
        public IActionResult GetByYear(int year)
        {
            var car = carService.GetCarByYear(year);
            if (car == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(car);
            }
        }

    }
}
