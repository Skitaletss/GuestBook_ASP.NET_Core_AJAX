using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuestBook.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required]
        [StringLength(256)]
        public string? Pwd { get; set; }

        [StringLength(64)]
        public string? Salt { get; set; }

        public ICollection<Message>? Messages { get; set; }
    }
}
