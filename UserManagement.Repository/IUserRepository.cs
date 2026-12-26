using UserManagement.Data.Models;

namespace UserManagement.Repository;

public interface IUserRepository
{
    Task<List<User>> Read(string? name, string? email, int? roleId);
    Task<User?> Find(int id);
    Task<User?> FindByEmail(string email);
    Task<User?> FindWithRole(int id);
    Task<User?> FindByRefreshToken(string hash, DateTime now);
    Task<bool> EmailExists(string email, int excludeId = 0);
    Task<int> CountByRole(int roleId);
    Task<int> RotateRefreshToken(int id, string oldHash, string newHash, DateTime now, DateTime expiry);
    void Add(User user);
    Task SaveChanges();
}
