namespace Botchi.Models
{
    public class PetModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int BaseHealth { get; set; }
        public int BaseHunger { get; set; }
        public int BaseHappiness { get; set; } = 100;
    }
}
