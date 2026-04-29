namespace Botchi.Models
{
    public class UserPetModel
    {
        public int Id { get; set; }
        public string? Nickname { get; set; }
        public int Level { get; set; } = 1;
        public int Health { get; set; }
        public int Hunger { get; set; }
        public int Happiness { get; set; }
        public double HealthDecayRate { get; set; }
        public double HungerIncreaseRate { get; set; }
        public double HappinessDecayRate { get; set; }
        public int PetModelId { get; set; } 
        public DateTime LastUpdated { get; set; }
        public PetModel BasePetModel { get; set; } = null!;

    }
}
