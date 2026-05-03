using Botchi.Data;
using Botchi.Domain;
using Botchi.Models;
using Microsoft.EntityFrameworkCore;

namespace Botchi.Services
{
    public class PetService : IPetService
    {
        private ApplicationDbContext _context;
        private ILogger<PetService> _logger;
        private PetStateCalculator _petStateCalculator;

        public PetService(ApplicationDbContext context, ILogger<PetService> logger, PetStateCalculator petStateCalculator)
        {
            _context = context;
            _logger = logger;
            _petStateCalculator = petStateCalculator;
        }


        public Task<UserPet> FeedPet(int userPetId)
        {
            throw new NotImplementedException();
        }

        public async Task<UserPet> Ping(int userPetId)
        {
            // For now take userpet and decrease its hunger by 1 

            var userPet = await _context.UserPets.Where(p => p.Id == userPetId).FirstOrDefaultAsync();

            if (userPet != null)
            {
                userPet = _petStateCalculator.CalculateState(userPet);
                userPet.LastUpdated = DateTime.Now;
                await _context.SaveChangesAsync();
                _logger.LogInformation($"{userPet.Nickname} hunger went up.");
                return userPet;
            }
            return null;

        }
    }
}
