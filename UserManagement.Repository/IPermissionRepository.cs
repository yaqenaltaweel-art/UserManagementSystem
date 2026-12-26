using UserManagement.Data.Models;

namespace UserManagement.Repository;

public interface IPermissionRepository
{
    Task<List<Permission>> Read(string? name);
    Task<Permission?> Find(int id);
    Task<List<Permission>> FindByIds(int[] ids);
    Task<bool> NameExists(string name, int excludeId = 0);
    void Add(Permission permission);
    Task SaveChanges();
}
