namespace UnitTestingPOC;

/// <summary>
/// Generic repository interface for dependency injection and mocking
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
}
