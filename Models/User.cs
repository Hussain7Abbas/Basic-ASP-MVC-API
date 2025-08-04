namespace MyFirstApi.Models
{
    public record User(int Id, string? Name, int? Age, bool? IsStudent);
}