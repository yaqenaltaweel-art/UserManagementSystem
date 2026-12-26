using UserManagement.Data.Models;

namespace UserManagement.Repository;

public interface IRoleRepository
{
    Task<List<Role>> Read(string? name);
    Task<Role?> Find(int id);
    Task<Role?> FindByName(string name);
    Task<bool> NameExists(string name, int excludeId = 0);
    void Add(Role role);
    Task SaveChanges();
}
