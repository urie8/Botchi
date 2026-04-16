
namespace Botchi.Services
{
    public class PetStateService : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Run through user pet records in database and check if they need update
            // Calculate the new stats and update database 
            throw new NotImplementedException();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
