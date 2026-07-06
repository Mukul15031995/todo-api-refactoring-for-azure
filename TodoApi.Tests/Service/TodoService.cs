using Moq;
using TodoApi.Interfaces;
using TodoApi.Models;
using TodoApi.Services;
using TodoApi.Tests.TestHelpers;

namespace TodoApi.Tests.Services;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository>
        _repository;

    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _repository =  new Mock<ITodoRepository>();
        _service = new TodoService( _repository.Object );
    }
    [Fact]
    public async Task GetAllAsync_ShouldReturnTodos()
    {
        var todos =TestData.GetTodos();

        _repository.Setup(x =>x.GetAllAsync()).ReturnsAsync(todos);

        var result =await _service.GetAllAsync();

        Assert.Equal( 2,result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTodo()
    {
        var todo =TestData.GetTodo();

    _repository.Setup(x =>x.GetByIdAsync(1)).ReturnsAsync(todo);

    var result =await _service.GetByIdAsync(1);

    Assert.NotNull(result);

    Assert.Equal( 1, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull()
    {
        _repository.Setup(x => x.GetByIdAsync(1)) .ReturnsAsync((Todo?)null);

        var result =await _service.GetByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTodo()
    {
        // Arrange
        var todo = TestData.GetTodo();

        _repository.Setup(x => x.CreateAsync(It.IsAny<Todo>())).ReturnsAsync(todo);

        // Act
        var result =await _service.CreateAsync(todo);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(1,result.Id);

        Assert.Equal("Task 1",result.Title);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrue()
    {
    // Arrange
        var todo = TestData.GetTodo();

        _repository .Setup(x => x.UpdateAsync(It.IsAny<Todo>())).ReturnsAsync(true);

    // Act
        var result =await _service.UpdateAsync(1, todo);

    // Assert
        Assert.True(result);
        Assert.Equal( 1,todo.Id);

        _repository.Verify(x => x.UpdateAsync(
            It.Is<Todo>(t => t.Id == 1)),Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse()
    {
    // Arrange

        var todo =TestData.GetTodo();

        _repository.Setup(x => x.UpdateAsync(It.IsAny<Todo>())).ReturnsAsync(false);

    // Act
        var result =await _service.UpdateAsync(1, todo);

    // Assert

        Assert.False(result);
        Assert.Equal(1,todo.Id);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue()
    {
        _repository.Setup(x =>x.DeleteAsync(1))
        .ReturnsAsync(true);

        var result =await _service.DeleteAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse()
    {
        _repository.Setup(x => x.DeleteAsync(1))
        .ReturnsAsync(false);

        var result =await _service.DeleteAsync(1);

        Assert.False(result);
    }
}