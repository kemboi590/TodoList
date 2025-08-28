using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoList.Models
{

    [Table("TodoTable", Schema = "todo")]
    public class Todo
    {
        [Key]
        public int TodoId { get; set; }
     
        public required string Title { get; set; }
        [Column("ShortDescription"), MaxLength(100), MinLength(10), Required]
        public required string Description { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int UserId { get; set; }
        public User User { get; set; }
    }
}


