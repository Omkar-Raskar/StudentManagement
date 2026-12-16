
using System;
using System.Linq;
using StudentManagement.Web.Data;

namespace StudentManagement.Web
{
    public partial class StudentDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudentDetails();
            }
        }

        private void LoadStudentDetails()
        {
            try
            {
                // Read StudentId from QueryString
                int studentId;

                bool isValidId = int.TryParse(
                    Request.QueryString["id"],
                    out studentId
                );

                if (!isValidId || studentId <= 0)
                {
                    lblMessage.Text = "Invalid student ID.";
                    return;
                }

                using (var context = new StudentManagementContext())
                {
                    var student = context.Students
                        .Where(s => s.StudentId == studentId)
                        .Select(s => new
                        {
                            s.StudentId,
                            s.StudentName,
                            s.Email,
                            s.Age,
                            DepartmentName =
                                s.Department.DepartmentName
                        })
                        .FirstOrDefault();

                    if (student == null)
                    {
                        lblMessage.Text = "Student not found.";
                        return;
                    }

                    lblStudentId.Text =
                        student.StudentId.ToString();

                    lblStudentName.Text =
                        Server.HtmlEncode(student.StudentName);

                    lblEmail.Text =
                        Server.HtmlEncode(student.Email);

                    lblAge.Text =
                        student.Age.ToString();

                    lblDepartment.Text =
                        Server.HtmlEncode(student.DepartmentName);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Student details loading failed: " + ex.ToString()
                );

                lblMessage.Text =
                    "Unable to load student details.";
            }
        }
    }
}
