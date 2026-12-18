using Microsoft.EntityFrameworkCore;

namespace RestAPI.Data;

public class User : DbContext
{
    public AppDbContext(DbContextOptions<User> options) : base(options) { }
    public DbSet<User> Users { get; set; }
}