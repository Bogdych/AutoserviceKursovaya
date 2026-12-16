namespace AutoService.Models;

public class Client : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; }   // дата и время регистрации клиента
}