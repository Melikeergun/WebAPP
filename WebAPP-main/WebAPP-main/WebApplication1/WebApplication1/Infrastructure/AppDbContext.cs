using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain;


namespace WebApplication1.Infrastructure
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<TodoItem> Todos => Set<TodoItem>();
    }
}
//EF Core ile ekleme/okuma/güncelleme burada yapılacak. 