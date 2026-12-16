
using System.Data.Entity;
using StudentManagement.Web.Models;

namespace StudentManagement.Web.Data
{
    public class StudentManagementContext : DbContext
    {
        public StudentManagementContext()
            : base("name=StudentManagementDb")
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }
    }
}
