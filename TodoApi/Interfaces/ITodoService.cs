using TodoApi.Models;
namespace TodoApi.Interfaces
{
    public interface ITodoService
    {
        Task<Todo> CreateAsync(Todo todo);

        Task<IEnumerable<Todo>> GetAllAsync();

        Task<Todo?> GetByIdAsync(int id);

       Task<bool>UpdateAsync(int id, Todo todo);

        Task<bool> DeleteAsync(int id);
    }
}