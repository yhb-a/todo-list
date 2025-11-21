using todo_list.Model;

namespace todo_list.Services
{
    public interface IUserService
    {
        Task AddUser(UserDTO userDto);
    }
}
