namespace Botchi.Models
{
    public class UserPet
    {
        public int Id { get; set; }
        public string? Nickname { get; set; }
        public int Level { get; set; } = 1;
        public double Health { get; set; }
        public double MaxHealth { get; set; }
        public double Hunger { get; set; }
        public double Happiness { get; set; }
        public double HealthIncreaseRate { get; set; }
        public double HealthDecayRate { get; set; }
        public double HungerIncreaseRate { get; set; }
        public double  HappinessIncreaseRate { get; set; }
        public double HappinessDecayRate { get; set; }
        public double Experience { get; set; }
        public double ExperienceIncreaseRate { get; set; }
        public double ExperienceToNextLevel { get; set; }
        public int PetId { get; set; } 
        public Pet BasePetModel { get; set; } = null!;
        public DateTime LastUpdated { get; set; }
    }
}
