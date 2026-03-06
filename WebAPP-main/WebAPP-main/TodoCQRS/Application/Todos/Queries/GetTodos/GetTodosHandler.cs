using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoCQRS.Application.Todos.Dtos;
using TodoCQRS.Infrastructure;

namespace TodoCQRS.Application.Todos.Queries.GetTodos;

public class GetTodosHandler : IRequestHandler<GetTodosQuery, List<TodoDto>>
{
    private readonly AppDbContext _context;

    public GetTodosHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoDto>> Handle(GetTodosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Todos
            .AsNoTracking()
            .Select(t => new TodoDto 
            {
                Id = t.Id,
                Title = t.Title,
                IsCompleted = t.IsCompleted
            })
            .ToListAsync(cancellationToken);
    }
}
