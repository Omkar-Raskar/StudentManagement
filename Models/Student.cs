
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Web.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string StudentName { get; set; }

        [Required]
        [StringLength(150)]
        public string Email { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        // Foreign key
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        // Navigation property
        public virtual Department Department { get; set; }
    }
}
