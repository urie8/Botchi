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


        public async Task<UserPet> FeedPet(int userPetId, int foodItemId)
        {
            var userpet = await _context.UserPets
                .FirstOrDefaultAsync(up => up.Id == userPetId);

            var foodItem = await _context.FoodItems
                .FirstOrDefaultAsync(item => item.Id == foodItemId);

            if (userpet != null && foodItem != null)
            {
                _petStateCalculator.CalculateState(userpet);    

                userpet.Hunger -= foodItem.HungerDecrease;
                userpet.Hunger = Math.Clamp(userpet.Hunger, 0, 100);

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{userpet.Nickname} ate some food, hunger is now {userpet.Hunger}");

                return userpet;
            }
            throw new ArgumentException("UserPet or FoodItem not found");
        }

        public async Task<UserPet> Ping(int userPetId)
        {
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
