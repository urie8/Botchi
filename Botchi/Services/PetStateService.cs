
using Botchi.Data;

namespace Botchi.Services
{
    public class PetStateService : BackgroundService
    {
        private Timer? _timer;
        private readonly IServiceProvider _services;
        private readonly ILogger<PetStateService> _logger;

        public PetStateService(IServiceProvider services, ILogger<PetStateService> logger)
        {
            _services = services;
            _logger = logger;
        }

        private void UpdatePetState(object? state)
        {
            using var scope = _services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); 

            var petsToUpdate = context.UserPets
                .Where(p => p.LastUpdated < DateTime.UtcNow.AddSeconds(-10))
                .ToList();

            foreach (var pet in petsToUpdate)
            {
                pet.Happiness++;
                _logger.LogInformation($"{pet.Nickname}'s happiness went up!");
            }

            context.SaveChanges();
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(UpdatePetState, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));

            return Task.CompletedTask; // important
        }


    }
}
