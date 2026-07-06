using Microsoft.EntityFrameworkCore;
using TodoApi.DbContexts;
using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Repositories
{
    public class TodoRepository: ITodoRepository
    {
        private readonly TodoDbContext _context;

        public TodoRepository(TodoDbContext context)
        {
            _context = context;
        }

        public async Task<Todo> CreateAsync(Todo todo)
        {
            todo.CreatedAt =DateTime.UtcNow;
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            return todo;
        }

        public async  Task<IEnumerable<Todo>> GetAllAsync()
        {
            return await _context.Todos
                .ToListAsync();
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            return await _context.Todos
                .FirstOrDefaultAsync(
                    x => x.Id == id);
        }

        public async Task<bool>UpdateAsync(Todo todo)
        {
            _context.Todos.Update(todo);

            var affected =
                await _context.SaveChangesAsync();

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var todo =await _context.Todos
                    .FindAsync(id);

            if (todo == null)
                return false;

            _context.Todos.Remove(todo);

            var affected =await _context
                    .SaveChangesAsync();

            return affected > 0;
        }
    }
}