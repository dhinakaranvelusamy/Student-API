using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Password { get; set; } = string.Empty;

        // One User → Many Students
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
