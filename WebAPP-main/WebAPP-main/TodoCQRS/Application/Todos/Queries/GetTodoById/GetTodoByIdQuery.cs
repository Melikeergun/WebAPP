using MediatR;
using TodoCQRS.Application.Todos.Dtos;

namespace TodoCQRS.Application.Todos.Queries.GetTodoById;

public record GetTodoByIdQuery(int Id) : IRequest<TodoDto?>;
