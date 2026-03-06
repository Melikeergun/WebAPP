using MediatR;
using TodoCQRS.Application.Todos.Dtos;

namespace TodoCQRS.Application.Todos.Queries.GetTodos;

public record GetTodosQuery() : IRequest<List<TodoDto>>;
