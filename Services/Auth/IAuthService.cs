using todo_list.Model;

namespace todo_list.Services.Auth
{
    public interface IAuthService
    {
        string CreateToken(User user);
    }
}
