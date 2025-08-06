using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;
using MyFirstApi.Dtos;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        return await _db.Users.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> Get(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        return user;
    }

    [HttpPost]
    public async Task<ActionResult<User>> Create(CreateUserDto createUserDto)
    {
        var user = new User
        {
            Name = createUserDto.Name,
            Age = createUserDto.Age,
            IsStudent = createUserDto.IsStudent
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateUserDto updateUserDto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        if (updateUserDto.Name != null)
            user.Name = updateUserDto.Name;
        if (updateUserDto.Age.HasValue)
            user.Age = updateUserDto.Age.Value;
        if (updateUserDto.IsStudent.HasValue)
            user.IsStudent = updateUserDto.IsStudent.Value;

        await _db.SaveChangesAsync();
        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return Ok(user);
    }
}
