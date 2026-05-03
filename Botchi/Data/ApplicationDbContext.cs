using Botchi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Botchi.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {
        } 

        public DbSet<Pet> Pets { get; set; }
        public DbSet<UserPet> UserPets { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
    }       
}
