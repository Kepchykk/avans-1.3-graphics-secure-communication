using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public class MemoryExampleObjectRepository : IEnvironment2DRepository
    {
        // Ignoring thread safety for simplicity
        private static List<ExampleObject> exampleObjects = [];

        public Task DeleteAsync(Guid id)
        {
            exampleObjects.Remove(exampleObjects.Single(x => x.Id == id));
            return Task.CompletedTask;
        }

        public Task InsertAsync(ExampleObject exampleObject)
        {
            exampleObjects.Add(exampleObject);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<ExampleObject>> SelectAsync()
        {
            return Task.FromResult(exampleObjects.AsEnumerable());
        }

        public Task<ExampleObject?> SelectAsync(Guid id)
        {
            return Task.FromResult(exampleObjects.SingleOrDefault(x => x.Id == id));
        }

        public async Task UpdateAsync(ExampleObject exampleObject)
        {
            await DeleteAsync(exampleObject.Id);
            await InsertAsync(exampleObject);
        }

        // Implementing IEnvironment2DRepository members

        public IEnumerable<Environment2D> GetAll()
        {
            // No Environment2D objects stored, return empty
            return Enumerable.Empty<Environment2D>();
        }

        public Environment2D? GetById(int id)
        {
            // No Environment2D objects stored, return null
            return null;
        }

        public Environment2D Create(Environment2D environment)
        {
            // No Environment2D objects stored, return input
            return environment;
        }

        public Environment2D? Update(int id, Environment2D environment)
        {
            // No Environment2D objects stored, return input
            return environment;
        }

        public bool Delete(int id)
        {
            // No Environment2D objects stored, return false
            return false;
        }
    }
}
