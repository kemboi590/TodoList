using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoList.DTOs;
using TodoList.Models;

namespace TodoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly TodoDbContext _db;

        public UserController(TodoDbContext db)
        {
            _db = db;
            
        }

        [HttpPost("createUser")]
        public async Task<ActionResult<User>> CreateUser([FromBody] UserDTO user)
        {
            if (!ModelState.IsValid) 
            { 
                return BadRequest("Some fields are missing");
            }

            var newUser = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
            };


            
             _db.Users.Add(newUser);

            //System.InvalidOperationException:
            ///'The entity type 'UserDTO' was not found. Ensure that the entity type has been added to the model.'

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateUser), newUser);
        }

        [HttpGet("getUsers")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _db.Users.ToListAsync();
            if(users == null)
            {
                return NotFound();
            }

            return Ok(users);
        }

    }
}


