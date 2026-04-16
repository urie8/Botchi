using Microsoft.AspNetCore.Identity;

namespace Botchi.Models
{
    public class UserModel : IdentityUser
    {
        public List<UserPetModel>? UserPets { get; set; }
    }
}
