using Botchi.Data;
using Botchi.Services;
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
        private readonly ILogger<PetController> _logger;
        private IPetService _petService;

        public PetController(ApplicationDbContext context, ILogger<PetController> logger, IPetService petService)
        {
            _context = context;
            _logger = logger;
            _petService = petService;
        }

        [HttpGet]
        [Route("pets")]
        public async Task<IActionResult> GetAllPets()
        {
            var pets = await _context.Pets.ToListAsync();
            return Ok(pets);
        }

        [HttpPut]
        [Route("feed")]
        public async Task<IActionResult> FeedPet(int userPetId, int foodItemId)
        {
            var result = await _petService.FeedPet(userPetId, foodItemId);

            if (result == null)
                return NotFound();

            return Ok(result);

        }

        [HttpPut]
        public async Task<IActionResult> Ping(int userPetId)
        {
            try
            {
                await _petService.Ping(userPetId);
                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
