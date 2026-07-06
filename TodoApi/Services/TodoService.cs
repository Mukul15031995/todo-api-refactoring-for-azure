using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService: ITodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            _repository = repository;
        }
        public async Task<Todo>CreateAsync(Todo todo)
        {
            return await _repository
                .CreateAsync(todo);
        }
        public async Task<IEnumerable<Todo>>GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<Todo?>GetByIdAsync(int id)
        {
            return await _repository
                .GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync( int id,Todo todo)
        {
            todo.Id = id;
            return await _repository
                .UpdateAsync(todo);
        }
        public async Task<bool>DeleteAsync(int id)
        {
            return await _repository
                .DeleteAsync(id);
        }
    }
}