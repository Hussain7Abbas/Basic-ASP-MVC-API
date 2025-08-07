using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;
using MyFirstApi.Dtos;
using Microsoft.AspNetCore.Authorization;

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

    // [Authorize(AppPermissions.CanViewUser)]
    [HttpGet]
    public async Task<ActionResult<List<AppUser>>> GetAll()
    {
        return await _db.AppUsers.ToListAsync();
    }

    [Authorize(AppPermissions.CanViewUser)]
    [HttpGet("{id}")]
    public async Task<ActionResult<AppUser>> Get(string id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null) return NotFound();
        return user;
    }

    [Authorize(AppPermissions.CanCreateUser)]
    [HttpPost]
    public async Task<ActionResult<AppUser>> Create(CreateAppUserDto createUserDto)
    {
        var user = new AppUser
        {
            Name = createUserDto.Name,
            Age = createUserDto.Age,
            IsStudent = createUserDto.IsStudent
        };

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [Authorize(AppPermissions.CanUpdateUser)]
    [HttpPut("{id}")]
    public async Task<ActionResult> Update([FromRoute] string id, [FromBody] UpdateAppUserDto updateUserDto)
    {
        var user = await _db.AppUsers.FindAsync(id);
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

    [Authorize(AppPermissions.CanDeleteUser)]
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null) return NotFound();

        _db.AppUsers.Remove(user);
        await _db.SaveChangesAsync();
        return Ok(user);
    }
}
