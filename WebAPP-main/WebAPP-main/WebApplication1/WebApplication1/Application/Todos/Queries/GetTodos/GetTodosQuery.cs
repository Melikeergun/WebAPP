using MediatR;
using WebApplication1.Application.Todos.Dtos;

namespace WebApplication1.Application.Todos.Queries.GetTodos
{
    public class GetTodosQuery : IRequest<List<TodoDto>>;
    
}
