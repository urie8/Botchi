using Botchi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Botchi.Services
{
    public interface IPetService
    {
        public Task<UserPetModel> FeedPet(int userPetId);
    }
}
