using Microsoft.EntityFrameworkCore;
using TodoCQRS.Domain;

namespace TodoCQRS.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TodoItem> Todos => Set<TodoItem>();
}
