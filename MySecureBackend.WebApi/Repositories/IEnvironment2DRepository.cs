using System.Collections.Generic;
using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public interface IEnvironment2DRepository
    {
        // van jesse - kunnen vertellen over async en await, en dat we hier een Task teruggeven omdat het een asynchrone operatie is die mogelijk tijd kost om te voltooien, zoals het ophalen van gegevens uit een database of het uitvoeren van een netwerkverzoek. Door een Task terug te geven, kunnen we de operatie uitvoeren zonder de hoofdthread te blokkeren, waardoor de applicatie responsief blijft.
        Task<IEnumerable<Environment2D>> GetAllByUserIdAsync(string userId);

        Task<Environment2D?> GetByIdAsync(int id, string userId);

        Task<Environment2D> CreateAsync(Environment2D environment);

        Task<bool> UpdateAsync(Environment2D environment, string userId);

        Task<bool> DeleteAsync(int id, string userId);
    }
}