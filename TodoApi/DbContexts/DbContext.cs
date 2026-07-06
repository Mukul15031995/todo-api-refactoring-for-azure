using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.DbContexts
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options): base(options)
        {

        }
        public DbSet<Todo> Todos { get; set; }
    }
}