using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApi.DbContexts;
using TodoApi.Interfaces;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;
using TodoApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDbContext>
(options =>{options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));

});
builder.Services.AddScoped<ITodoService,TodoService>();
builder.Services.AddScoped<ITodoRepository,TodoRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
//app.UseAuthorization();
app.MapControllers();
app.Run();

