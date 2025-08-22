using Car_Management_System.Data;
using Car_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Car_Management_System.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class OwnerController : ControllerBase
    {
        private readonly CarDbContext _context;

        public OwnerController(CarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOwners()
        {
            var owners = await _context.Owners
                .Include(o => o.Cars)               // eager load cars
                .ToListAsync();
            return Ok(owners);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetOwnerById(int id)
        {
            var owner = await _context.Owners
                .Include(o => o.Cars)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (owner == null) return NotFound();
            return Ok(owner);
        }

        [HttpPost]
        public async Task<ActionResult> AddOwner(Owner owner)
        { 
            _context.Owners.Add(owner);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOwnerById), new { id= owner.Id},owner);
        }



    }
}
