using MediatR;
using TodoCQRS.Domain;
using TodoCQRS.Infrastructure;

namespace TodoCQRS.Application.Todos.Commands.CreateTodo;

public class CreateTodoHandler : IRequestHandler<CreateTodoCommand, int>
{
    private readonly AppDbContext _context;

    public CreateTodoHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = new TodoItem
        {
            Title = request.Title
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync(cancellationToken);

        return todo.Id;
    }
}
