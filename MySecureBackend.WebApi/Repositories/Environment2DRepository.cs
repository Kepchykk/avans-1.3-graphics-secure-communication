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
    }
}