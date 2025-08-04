using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }

        private static readonly List<User> users = new()
        {
            new User(1, "Hussain", 25, true),
            new User(2, "Ali", 30, false),
            new User(3, "Sara", 22, true)
        };

        [HttpGet]
        public ActionResult<List<User>> GetAll()
        {
            return users;
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return user;
        }

        [HttpGet("search")]
        public ActionResult<string> Search([FromQuery] string name)
        {
            return $"Searching for user with name: {name}";
        }

        [HttpPost]
        public ActionResult<User> Create([FromBody] CreateUserDto newUser)
        {
            var user = new User(users.Count + 1, newUser.Name, newUser.Age, newUser.IsStudent);
            users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public ActionResult<User> Update([FromRoute] int id, [FromBody] UpdateUserDto updatedUserDto)
        {
            var index = users.FindIndex(u => u.Id == id);
            if (index == -1) return NotFound();

            users[index] = new User(id, updatedUserDto.Name, updatedUserDto.Age, updatedUserDto.IsStudent);
            return Ok(updatedUserDto);
        }

        [HttpPatch("{id}")]
        public ActionResult<User> UpdatePartial([FromRoute] int id, [FromBody] UpdateUserDto updatedUserDto)
        {
            var index = users.FindIndex(u => u.Id == id);
            if (index == -1) return NotFound();

            users[index] = new User(id, updatedUserDto.Name ?? users[index].Name, updatedUserDto.Age ?? users[index].Age, updatedUserDto.IsStudent ?? users[index].IsStudent);
            return Ok(updatedUserDto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            users.Remove(user);
            return NoContent();
        }
    }
}