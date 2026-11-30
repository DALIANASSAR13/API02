using System.ComponentModel.DataAnnotations;

namespace CoursesAPI.Entities
{
    public class Department
    {
        [Key]
        public int stID { get; set; }
        public string Name { get; set; } = null!;

        public List<Course>? Courses { get; set; }
    }
}