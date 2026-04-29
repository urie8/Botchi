namespace Botchi.Models
{
    public class PetModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int BaseHealth { get; set; }
        public int BaseHunger { get; set; } = 0;
        public int BaseHappiness { get; set; } = 100;
        public double BaseHealthDecayRate { get; set; } = 0.1;
        public double BaseHungerIncreaseRate { get; set; } = 0.1;
        public double BaseHappinessDecayRate { get; set; } = 0.1;

    }
}
