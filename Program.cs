using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using M.Volovyk_TestTask.Data;
using M.Volovyk_TestTask.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=todos.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGet("/todos", async (AppDbContext db) =>
    await db.Todos.ToListAsync())
    .WithName("GetAllTodos");

app.MapGet("/todos/{id:int}", async (int id, AppDbContext db) =>
    await db.Todos.FindAsync(id) is Todo todo
        ? Results.Ok(todo)
        : Results.NotFound())
    .WithName("GetTodoById");

app.MapGet("/todos/incoming/{filter}", async (string filter, AppDbContext db) =>
{
    var now = DateTime.UtcNow.Date;
    IQueryable<Todo> q = filter.ToLower() switch
    {
        "today" => db.Todos.Where(t => t.ExpiryDate.Date == now),
        "nextday" => db.Todos.Where(t => t.ExpiryDate.Date == now.AddDays(1)),
        "week" => db.Todos.Where(t => t.ExpiryDate.Date >= now && t.ExpiryDate.Date <= now.AddDays(7)),
        _ => db.Todos
    };
    return Results.Ok(await q.ToListAsync());
}).WithName("GetIncomingTodos");

app.MapPost("/todos", async (Todo todo, AppDbContext db) =>
{
    var validationResults = new List<ValidationResult>();
var ctx = new ValidationContext(todo, null, null);
if (!Validator.TryValidateObject(todo, ctx, validationResults, true))
    return Results.BadRequest(validationResults);

db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
}).WithName("CreateTodo");

app.MapPut("/todos/{id:int}", async (int id, Todo inputTodo, AppDbContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    var validationResults = new List<ValidationResult>();
var ctx = new ValidationContext(inputTodo, null, null);
if (!Validator.TryValidateObject(inputTodo, ctx, validationResults, true))
    return Results.BadRequest(validationResults);

todo.Title = inputTodo.Title;
    todo.Description = inputTodo.Description;
    todo.ExpiryDate = inputTodo.ExpiryDate;
    todo.PercentComplete = inputTodo.PercentComplete;
    todo.IsDone = inputTodo.IsDone;

    await db.SaveChangesAsync();
    return Results.Ok(todo);
}).WithName("UpdateTodo");

app.MapPut("/todos/{id:int}/complete/{percent:int}", async (int id, int percent, AppDbContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.PercentComplete = Math.Clamp(percent, 0, 100);
    await db.SaveChangesAsync();
    return Results.Ok(todo);
}).WithName("SetPercentComplete");

app.MapPut("/todos/{id:int}/done", async (int id, AppDbContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.IsDone = true;
    todo.PercentComplete = 100;
    await db.SaveChangesAsync();
    return Results.Ok(todo);
}).WithName("MarkDone");

app.MapDelete("/todos/{id:int}", async (int id, AppDbContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    db.Todos.Remove(todo);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteTodo");

app.Run();
