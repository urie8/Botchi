using Botchi.Models;

namespace Botchi.Domain
{
    public class PetStateCalculator
    {
        public UserPet CalculateState(UserPet pet)
        {
            //var time = (DateTime.Now - pet.LastUpdated).TotalMinutes;
            var time = 100;

            var hunger = pet.Hunger + pet.HungerIncreaseRate * time;
            var health = pet.Health;
            var happiness = pet.Happiness;

            if (hunger > 50)
                health -= pet.HealthDecayRate * time;

            if (hunger > 60)
                happiness -= pet.HappinessDecayRate * time;

            if (health / pet.MaxHealth < 0.6)
                happiness -= pet.HappinessDecayRate * time;

            if (happiness < 40)
                health -= pet.HealthDecayRate * time;

            if (hunger < 50)
                health += pet.HealthIncreaseRate * time;

            if (health > 60)
                happiness += pet.HappinessIncreaseRate * time;


            pet.Hunger = hunger;
            pet.Health = health;
            pet.Happiness = happiness;

            ClampStats(pet);
            return pet;
        }

        private void ClampStats(UserPet pet)
        {
            pet.Hunger = Math.Clamp(pet.Hunger, 0, 100);
            pet.Happiness = Math.Clamp(pet.Happiness, 0, 100);
            pet.Health = Math.Clamp(pet.Health, 0, pet.MaxHealth);
        }
    }
}
