using UserManagement.Data.Models;

namespace UserManagement.Repository;

public interface ISeedRepository
{
    Task EnsureCreated();
    Task<bool> AdminExists();
    Task Save(Role admin, Role viewer, User user);
}
