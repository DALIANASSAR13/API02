using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CoursesAPI.Entities
{
    public class Course
    {
        public int ID { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string? Crs_name { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(150)")]
        public string crs_desc { get; set; }

        public int? Duration { get; set; }

        [ForeignKey("department")]
        public int? DeptId { get; set; }

        // [JsonIgnore]
        public Department? department { get; set; }
    }
}