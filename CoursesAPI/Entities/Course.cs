using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoursesAPI.Entities // تأكد إن الاسم ده مطابق لاسم البروجكت بتاعك
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string? Crs_name { get; set; } // علامة ? معناها Allow Nulls

        [Required]
        [Column(TypeName = "nvarchar(150)")]
        public string crs_desc { get; set; } = string.Empty; // لا يقبل Null

        public int? Duration { get; set; } // علامة ? معناها Allow Nulls
    }
}