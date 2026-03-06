using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoCQRS.Infrastructure;

namespace TodoCQRS.Application.Todos.Commands.CompleteTodo;

public class CompleteTodoHandler : IRequestHandler<CompleteTodoCommand, bool>
{
    private readonly AppDbContext _context;

    public CompleteTodoHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CompleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _context.Todos.FindAsync(new object[] { request.Id }, cancellationToken);
        
        if (todo is null) return false;

        todo.IsCompleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
