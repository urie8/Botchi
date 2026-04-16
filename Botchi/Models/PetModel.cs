namespace Botchi.Models
{
    public class PetModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int BaseHealth { get; set; }
        public int BaseHunger { get; set; }
        public int BaseHappiness { get; set; } = 100;
    }
}
