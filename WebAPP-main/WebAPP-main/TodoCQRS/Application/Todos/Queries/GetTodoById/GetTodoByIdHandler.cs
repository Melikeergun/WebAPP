using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoCQRS.Application.Todos.Dtos;
using TodoCQRS.Infrastructure;

namespace TodoCQRS.Application.Todos.Queries.GetTodoById;

public class GetTodoByIdHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
{
    private readonly AppDbContext _context;

    public GetTodoByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var todo = await _context.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (todo is null) return null;

        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted
        };
    }
}
