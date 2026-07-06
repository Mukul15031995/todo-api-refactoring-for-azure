using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.Interfaces;
using TodoApi.Models;
using TodoApi.Tests.TestHelpers;

namespace TodoApi.Tests.Controllers;

public class TodoControllerTests
{
    private readonly Mock<ITodoService>
        _service; 

    private readonly TodoController
        _controller;

    public TodoControllerTests()
    {
        _service =
            new Mock<ITodoService>();

        _controller =
            new TodoController(

                _service.Object

            );
    }

    [Fact]
    public async Task
        GetById_ReturnsOk()
    {
        // Arrange

        var todo =

            TestData.GetTodo();

        _service

            .Setup(

                x =>

                    x.GetByIdAsync(1)

            )

            .ReturnsAsync(todo);

        // Act

        var result =

            await _controller

                .GetById(1);

        // Assert

        Assert.IsType<

            OkObjectResult

        >

        (

            result

        );
    }

    [Fact]
    public async Task
        GetById_ReturnsNotFound()
    {
        _service

            .Setup(

                x =>

                    x.GetByIdAsync(1)

            )

            .ReturnsAsync(

                (Todo?)null

            );

        var result =

            await _controller

                .GetById(1);

        Assert.IsType<

            NotFoundResult

        >

        (

            result

        );
    }

    [Fact]
    public async Task
        Create_ReturnsCreated()
    {
        // Arrange

        var request =

            TestData.GetCreateRequest();

        var todo =

            TestData.GetTodo();

        _service

            .Setup(

                x =>

                    x.CreateAsync(

                        It.IsAny<Todo>()

                    )

            )

            .ReturnsAsync(todo);

        // Act

        var result =

            await _controller

                .Create(request);

        // Assert

        Assert.IsType<

            CreatedAtActionResult

        >

        (

            result

        );
    }

    [Fact]
    public async Task
        Delete_ReturnsNoContent()
    {
        _service

            .Setup(

                x =>

                    x.DeleteAsync(1)

            )

            .ReturnsAsync(true);

        var result =

            await _controller

                .Delete(1);

        Assert.IsType<

            NoContentResult

        >

        (

            result

        );
    }
}