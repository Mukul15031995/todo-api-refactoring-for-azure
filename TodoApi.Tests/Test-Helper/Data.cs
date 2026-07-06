using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Tests.TestHelpers;

public static class TestData
{
    public static Todo GetTodo()
    {
        return new Todo
        {
            Id = 1,
            Title = "Task 1",
            Description = "Sample Description",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static List<Todo> GetTodos()
    {
        return new()
        {
            new Todo
            {
                Id = 1,
                Title = "Title",
                Description = "Description",
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            },

            new Todo
            {
                Id = 2,
                Title = "Title",
                Description = "Description",
                IsCompleted = true,
                CreatedAt = DateTime.UtcNow
            }
        };
    }

    public static CreateTodoRequest GetCreateRequest()
    {
        return new CreateTodoRequest
        {
            Title = "Task 1",
            Description = "New Description",
            IsCompleted = false
        };
    }

    public static UpdateTodoRequest GetUpdateRequest()
    {
        return new UpdateTodoRequest
        {
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true
        };
    }
}