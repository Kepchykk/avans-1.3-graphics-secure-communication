using System.Threading.Tasks;
using System.Linq;
using MySecureBackend.WebApi.Models;


namespace MySecureBackend.WebApi.Repositories
{
    public class Environment2DRepository : IEnvironment2DRepository
    {
        private static List<Environment2D> _environments = new List<Environment2D>();
        private static int _nextId = 1;

        public IEnumerable<Environment2D> GetAll()
        {
            return _environments;
        }

        public Environment2D? GetById(int id)
        {
            return _environments.FirstOrDefault(e => e.Id == id);
        }

        public Environment2D Create(Environment2D environment)
        {
            environment.Id = _nextId++;
            _environments.Add(environment);
            return environment;
        }

        public Environment2D? Update(int id, Environment2D environment)
        {
            var existing = GetById(id);
            if (existing == null)
                return null;

            existing.Name = environment.Name;
            existing.MaxHeight = environment.MaxHeight;
            existing.MaxLength = environment.MaxLength;
            existing.UserId = environment.UserId;

            return existing;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null)
                return false;

            _environments.Remove(existing);
            return true;
        }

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