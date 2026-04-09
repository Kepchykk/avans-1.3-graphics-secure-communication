public interface IObject2DRepository
{
    Task<IEnumerable<Object2D>> GetByEnvironmentId(int environmentId, string userId);

    Task<Object2D> Create(Object2D object2D);
    Task<bool> Delete(int id, string userId);


}
