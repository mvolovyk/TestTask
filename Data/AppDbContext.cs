using Microsoft.EntityFrameworkCore;
using M.Volovyk_TestTask.Models;

namespace M.Volovyk_TestTask.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Todo> Todos => Set<Todo>();
}
