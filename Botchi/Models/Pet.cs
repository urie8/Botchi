namespace Botchi.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public double BaseHealth { get; set; }
        public double BaseHunger { get; set; } = 0;
        public double BaseHappiness { get; set; } = 100;
        public double BaseHealthIncreaseRate { get; set; } = 1;
        public double BaseHealthDecayRate { get; set; } = 0.01;
        public double BaseHungerIncreaseRate { get; set; } = 1;
        public double BaseHappinessIncreaseRate { get; set; } = 0.2;
        public double BaseHappinessDecayRate { get; set; } = 0.1;
        public double BaseExperience { get; set; }
        public double BaseExperienceIncreaseRate { get; set; }
        public double BaseExperienceToNextLevel { get; set; }

    }
}
