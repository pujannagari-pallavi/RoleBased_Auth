using System.ComponentModel.DataAnnotations;

namespace jwt_practice.Models
{
    public class course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string? CourseName { get; set; }
        [Required]
        public string? CourseDescription { get; set; }
    }



    }
