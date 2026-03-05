using System.Threading.Tasks;
using System.Linq;
using MySecureBackend.WebApi.Models;


namespace MySecureBackend.WebApi.Repositories
{
    public class Environment2DRepository : IEnvironment2DRepository
    {
        private static List<Environment2D> _environments = new List<Environment2D>();
        private static int _nextId = 1;



        public Task<IEnumerable<Environment2D>> GetAllByUserIdAsync(string userId)
        {
            var result = _environments.Where(e => e.UserId == userId);
            return Task.FromResult(result.AsEnumerable());
        }

        public Task<Environment2D?> GetByIdAsync(int id, string userId)
        {
            var environment = _environments.FirstOrDefault(e => e.Id == id && e.UserId == userId);
            return Task.FromResult(environment);
        }

        public Task<Environment2D> CreateAsync(Environment2D environment)
        {
            environment.Id = _nextId++;
            _environments.Add(environment);
            return Task.FromResult(environment);
        }

        public Task<bool> UpdateAsync(Environment2D environment, string userId)
        {
            var existing = _environments.FirstOrDefault(e => e.Id == environment.Id && e.UserId == userId);
            if (existing == null)
                return Task.FromResult(false);

            existing.Name = environment.Name;
            existing.MaxHeight = environment.MaxHeight;
            existing.MaxLength = environment.MaxLength;
            // UserId is not updated for security reasons

            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id, string userId)
        {
            var existing = _environments.FirstOrDefault(e => e.Id == id && e.UserId == userId);
            if (existing == null)
                return Task.FromResult(false);

            _environments.Remove(existing);
            return Task.FromResult(true);
        }
    }
}