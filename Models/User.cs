using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoList.Models
{
    [Table("UserTable", Schema ="todo")]
    public class User
    {
        public int UserId { get; set; }
        public required string FirstName { get; set; }
        [Column("LName"), MaxLength(15), MinLength(3), Required]
        public required string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<Todo?> Todos { get; set; }
    }
}



