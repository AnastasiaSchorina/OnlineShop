using OnlineShopWebApplication.Areas.Admin.Models;

namespace OnlineShopWebApplication.Storages
{
    public interface IUserStorage
    {
        List<UserViewModel> GetAll();
        void Add(UserViewModel user);
        UserViewModel TryGetById(Guid id);
        void Delete(Guid id);
        void Update(UserViewModel user);
        void ChangePassword(string login, string newPassword);
        UserViewModel? TryGetByLogin(string login);
        void ChangeRole(string login, RoleViewModel? newRole);
    }

    public class UserStorage: IUserStorage
    {
        private readonly List<UserViewModel> _users = new List<UserViewModel>();

       
        public List<UserViewModel> GetAll() => _users; 

        public void Add(UserViewModel user)
        {
            user.CreationDateTime = DateTime.Now;
            user.Id = Guid.NewGuid();
            _users.Add(user);
        }

        public UserViewModel? TryGetById(Guid id) =>  _users.FirstOrDefault(user => user.Id == id);
      
        public void Delete(Guid id)
        {
           var user = TryGetById(id);
            if (user != null)          
            _users.Remove(user);
        }

        public void ChangePassword(string login, string newPassword)  
        {
            var existingUser = TryGetByLogin(login);

            if (existingUser != null)
            {
                existingUser.Password = newPassword;
            }              
        }

        public void Update(UserViewModel user)
        {
            var existingUser = TryGetById(user.Id);

            if (existingUser != null)
            {
                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;
                existingUser.Phone = user.Phone;
            }
        }

        public void ChangeRole(string login, RoleViewModel? newRole)
        {
            var existingUser = TryGetByLogin(login);

            if (existingUser != null)
            {
                existingUser.Role = newRole;
            }
        }

        public UserViewModel? TryGetByLogin(string login) =>
    _users.FirstOrDefault(user => user.Login == login);
    }
}
