using Botchi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Botchi.Services
{
    public interface IPetService
    {
        public Task<UserPet> FeedPet(int userPetId, int foodItemId);
        public Task<UserPet> Ping(int userPetId);
    }
}
