using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS.Domain
{
    public class Quiz
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        public int CourseId { get; set; }
        [JsonIgnore]
        public Course? Course { get; set; }
    }
}
