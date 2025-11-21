using todo_list.Model;

namespace todo_list.Repository
{
    public interface IUserRepository
    {
        Task AddUser(User user);
    }
}
