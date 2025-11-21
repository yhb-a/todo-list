using Microsoft.AspNetCore.Identity;
using todo_list.Model;
using todo_list.Repository;

namespace todo_list.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public async Task AddUser(UserDTO userDto)
        {
            // It’s used to hash passwords securely before storing them in a database.
            // Never store plain text passwords. Hashing protects your users if your database is compromised.

            var user = new User();

            var hashedPassword = new PasswordHasher<User>()
                                    .HashPassword(user, user.Password);

            user.Email = userDto.Email;
            user.Name = userDto.Name;
            user.Password = hashedPassword;

            await userRepository.AddUser(user);
        }
    }
}
