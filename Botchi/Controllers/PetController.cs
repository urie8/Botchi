using Botchi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Botchi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PetController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("pets")]
        public async Task<IActionResult> GetAllPets()
        {
            var pets = await _context.Pets.ToListAsync();
            return Ok(pets);
        }
    }
}
