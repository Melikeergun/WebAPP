using MediatR;

namespace TodoCQRS.Application.Todos.Commands.CompleteTodo;

public record CompleteTodoCommand(int Id) : IRequest<bool>;
