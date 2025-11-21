namespace todo_list.DbContext
{
    using Microsoft.EntityFrameworkCore;
    using todo_list.Model;

    // Using primary constructor to accept DbContextOptions and pass it to the base DbContext class
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // Define a DbSet for the User entity to represent the Users table in the database
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Database → Like a filing cabinet.
            // Schema → Like a folder inside that cabinet.
            // Table → A file inside the folder.

            // Set the default schema for all tables in this context
            modelBuilder.HasDefaultSchema("users");

            // Call the base method to ensure any default behavior is applied
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(entity => entity.Id);
            modelBuilder.Entity<User>().HasIndex(entity => entity.Email).IsUnique();
        }
    }
}
