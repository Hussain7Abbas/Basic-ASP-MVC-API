namespace MyFirstApi.Models;

public class AppUser
{
    public int Id { get; set; }  // EF will treat this as the primary key by convention
    public required string Name { get; set; }
    public int Age { get; set; }
    public bool IsStudent { get; set; }
}