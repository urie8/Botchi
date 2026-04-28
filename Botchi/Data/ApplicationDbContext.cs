using Botchi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Botchi.Data
{
    public class ApplicationDbContext : IdentityDbContext<UserModel>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {
        } 

        public DbSet<PetModel> Pets { get; set; }
        public DbSet<UserPetModel> UserPets { get; set; }
    }       
}
