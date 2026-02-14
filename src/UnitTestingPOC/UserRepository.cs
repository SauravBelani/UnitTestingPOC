using UnitTestingPOC.Models;

namespace UnitTestingPOC;

/// <summary>
/// Concrete implementation - can be used for integration-style tests or as reference for mocks
/// </summary>
public class UserRepository : IRepository<User>
{
    private readonly List<User> _users = [];

    public Task<User?> GetByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }

    public Task<IEnumerable<User>> GetAllAsync() => Task.FromResult<IEnumerable<User>>(_users.ToList());

    public Task AddAsync(User entity)
    {
        _users.Add(entity);
        return Task.CompletedTask;
    }
}
