namespace WebApplication1.Application.Todos.Dtos
{
       public record TodoDto(int Id, string Title, bool IsCompleted , DateTime CreatedAt);
    
}
// entitiy direk API response yapmak ilerde güvenlik açıkları oluşturabilir o yüzden burdan 