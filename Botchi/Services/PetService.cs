using Botchi.Data;
using Botchi.Models;
using Microsoft.EntityFrameworkCore;

namespace Botchi.Services
{
    public class PetService : IPetService
    {
        private ApplicationDbContext _context;
        private ILogger<PetService> _logger;

        public PetService(ApplicationDbContext context, ILogger<PetService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<UserPetModel> FeedPet(int userPetId)
        {
            // For now take userpet and decrease its hunger by 1 

            var userPet = await _context.UserPets.Where(p => p.Id == userPetId).FirstOrDefaultAsync();

            if (userPet != null)
            {
                userPet.Hunger--;
                await _context.SaveChangesAsync();
                _logger.LogInformation($"{userPet.Nickname} ate some food, he seems happy.");
                return userPet;
            }
            return null;

        }
    }
}
