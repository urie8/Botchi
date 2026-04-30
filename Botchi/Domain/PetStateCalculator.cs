using Botchi.Models;

namespace Botchi.Domain
{
    public class PetStateCalculator
    {
        public DateTime HungerAboveThreshold { get; set; }

        public UserPet CalculateState(UserPet pet)
        {
            var timePassed = (DateTime.Now - pet.LastUpdated).TotalMinutes;
            var lastHunger = pet.Hunger;

            // Individual increase rate
            pet.Hunger += (pet.HungerIncreaseRate * timePassed);

            // If hunger has been over 50
            if(lastHunger > 50 && pet.Hunger > 50)
            {
                pet.Health -= pet.HealthDecayRate * timePassed;
                return pet;
            }

            else if(lastHunger < 50 && pet.Hunger > 50)
            {
                // If pet hunger was not over threshold before last check but is now
                // Calculate how long pet has been over 50 and how much health dmg taken

                var timeTo50 = (50 - lastHunger) / pet.HungerIncreaseRate;
                var timeOver50 = timePassed - timeTo50;
                pet.Health -= 2 * timeOver50;

            }

            return pet;

        }

    }
}
