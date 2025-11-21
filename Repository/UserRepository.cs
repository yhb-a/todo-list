using todo_list.DbContext;
using todo_list.Model;

namespace todo_list.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task AddUser(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();   
        }
    }
}
