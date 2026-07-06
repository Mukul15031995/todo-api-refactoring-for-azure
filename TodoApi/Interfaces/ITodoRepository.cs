using TodoApi.Models;
namespace TodoApi.Interfaces
{
    public interface ITodoRepository
    {
        Task<Todo> CreateAsync(Todo todo);

        Task<IEnumerable<Todo>> GetAllAsync();

        Task<Todo?> GetByIdAsync(int id);
        Task<bool>UpdateAsync(Todo todo);

        Task<bool> DeleteAsync(int id);
    }
}