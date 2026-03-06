using MediatR;

namespace TodoCQRS.Application.Todos.Commands.CreateTodo;

public record CreateTodoCommand(string Title) : IRequest<int>;
