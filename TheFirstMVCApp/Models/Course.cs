using System.ComponentModel.DataAnnotations;

namespace TheFirstMVCApp.Models
{
    public class Course
    {
        [Key]
        public int CourseID { get; set; }
        [Required]
        public string CourseName { get; set; }
        [Required]
        public string CourseDesc { get; set; }
        [Required]
        public string CourseImage { get; set; }
    }
}
