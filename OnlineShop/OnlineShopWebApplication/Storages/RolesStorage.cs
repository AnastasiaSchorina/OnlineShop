using OnlineShopWebApplication.Areas.Admin.Models;

namespace OnlineShopWebApplication.Storages
{
    public interface IRolesStorage
    {
        void Add(RoleViewModel role);
        List<RoleViewModel> GetAll();
        void Remove(Guid id);
        RoleViewModel? GetById(Guid id);

        RoleViewModel? GetByName(string name);
    }

    public class RolesStorage : IRolesStorage
    {
        private List<RoleViewModel> _roles;  

        public RolesStorage() 
        {
            _roles =
        [
            new RoleViewModel() { Id = Guid.NewGuid(), Name = "Admin"},
                new RoleViewModel() { Id = Guid.NewGuid(), Name = "Moderator"},
                new RoleViewModel() { Id = Guid.NewGuid(), Name = "User"},
                new RoleViewModel() { Id = Guid.NewGuid(), Name = "Developer"},
                new RoleViewModel() { Id = Guid.NewGuid(), Name = "Guest"},
            ];
        }
        public void Add(RoleViewModel role)
        {
            _roles.Add(new RoleViewModel() {Id = Guid.NewGuid(), Name= role.Name});
        }

        public List<RoleViewModel> GetAll() => _roles;

        public void Remove(Guid id) 
        {
            var role = GetById(id);
            _roles.Remove(role);          
        }

        public RoleViewModel? GetById(Guid id)
        {
            return _roles.FirstOrDefault(role => role.Id == id);
        }

        public RoleViewModel? GetByName(string name)
        {
            return _roles.FirstOrDefault(r => r.Name == name);
        }
    }

}
