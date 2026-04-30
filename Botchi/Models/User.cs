using Microsoft.AspNetCore.Identity;

namespace Botchi.Models
{
    public class User : IdentityUser
    {
        public List<UserPet>? UserPets { get; set; }
    }
}
