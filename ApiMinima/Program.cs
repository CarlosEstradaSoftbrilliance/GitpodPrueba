using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
}

Todo[] sampleTodos =
[
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2))),
    new(6, "Do the dishes", DateOnly.FromDateTime(DateTime.Now),true),
];

ProblemDetails problemDetails = new ProblemDetails()
{
    Title = "Error en la validación de los datos",
    Detail = "El id ingresado no es el correcto",
    Status = 400,
    Type = "https://website.net/code-error-1",
};

var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () => sampleTodos)
        .WithName("GetTodos");

todosApi.MapGet("/complete", () => sampleTodos.Where(t => t.IsComplete).ToArray()).
    WithName("GetCompletedTodos");

todosApi.MapGet("/{id}", Results<Ok<Todo>, BadRequest<ProblemDetails>> (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? TypedResults.Ok(todo)
        : TypedResults.BadRequest(problemDetails))
    .WithName("GetTodoById");

todosApi.MapPost("/todoitems", (Todo todo) =>
{
    sampleTodos.Append(todo);
    return Results.Created($"/todoitems/{todo.Id}", todo);
});

todosApi.MapPut("/todoitems/{id}", (Todo inputTodo, int id) =>
{
    var todo = sampleTodos.FirstOrDefault(p=>p.Id==id);

    if (todo is null) return Results.NotFound();

    var newTodo= todo with { Title = inputTodo.Title, DueBy = inputTodo.DueBy, IsComplete = inputTodo.IsComplete };
    sampleTodos.Replace(todo, newTodo);

    return Results.NoContent();
}).AddEndpointFilter(async (efiContext, next) =>
{
    var tdparam = efiContext.GetArgument<Todo>(0);

    var validationError = Utilities.IsValid(tdparam);

    if (!string.IsNullOrEmpty(validationError))
    {
        return Results.Problem(validationError);
    }
    return await next(efiContext);
});

app.Run();

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
