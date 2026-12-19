using Microsoft.EntityFrameworkCore;
using RestAPI.Models;

namespace RestAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    DbSet<User> Users { get; set; } = null!;
    DbSet<Product> Products { get; set; } = null!;
}