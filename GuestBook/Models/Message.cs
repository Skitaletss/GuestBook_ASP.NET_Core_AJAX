using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuestBook.Models
{
    [Table("Messages")]
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("Id_User")]
        public int IdUser { get; set; }

        [Required]
        [Column("Message")]
        public string? MessageText { get; set; }

        [Required]
        public DateTime MessageDate { get; set; }

        [ForeignKey("IdUser")]
        public User? User { get; set; }
    }
}
