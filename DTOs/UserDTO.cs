using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TodoList.Models;

namespace TodoList.DTOs
{
    public class UserDTO
    {
        public required string FirstName { get; set; }

        public required string LastName { get; set; }
    
        public string Email { get; set; }
 
 
    }
}
