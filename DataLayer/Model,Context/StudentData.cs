using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StudentApp.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Age { get; set; }

        // Foreign key
        [Required]
        public int UserId { get; set; }

        // Navigation property
        [JsonIgnore] // Prevent circular reference when serializing
        public User? User { get; set; }
    }
}
