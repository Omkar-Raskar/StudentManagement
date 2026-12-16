
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Web.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        // One department can have many students.
        public virtual ICollection<Student> Students { get; set; }
    }
}
