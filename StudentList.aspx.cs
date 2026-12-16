
using StudentManagement.Web.Data;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace StudentManagement.Web
{
    public partial class StudentList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
            }
        }


        protected void gvStudents_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewStudent")
            {
                int studentId;

                if (int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out studentId))
                {
                    Response.Redirect(
                        "StudentDetails.aspx?id=" + studentId
                    );
                }
            }
        }

        protected void gvStudents_RowEditing(
    object sender,
    System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;

            LoadStudents();
        }

        protected void gvStudents_RowCancelingEdit(
    object sender,
    System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;

            LoadStudents();
        }



        protected void gvStudents_RowUpdating(
    object sender,
    GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvStudents.Rows[e.RowIndex];

                // Get primary key
                int studentId = Convert.ToInt32(
                    gvStudents.DataKeys[e.RowIndex].Value
                );

                // Find edit controls
                TextBox txtName =
                    (TextBox)row.FindControl("txtEditStudentName");

                TextBox txtEmail =
                    (TextBox)row.FindControl("txtEditEmail");

                TextBox txtAge =
                    (TextBox)row.FindControl("txtEditAge");

                // Read values
                string studentName = txtName.Text.Trim();
                string email = txtEmail.Text.Trim();

                int age;

                // Validate values
                if (string.IsNullOrWhiteSpace(studentName))
                {
                    lblMessage.Text = "Student name is required.";
                    e.Cancel = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    lblMessage.Text = "Email is required.";
                    e.Cancel = true;
                    return;
                }

                if (!int.TryParse(txtAge.Text.Trim(), out age) ||
                    age < 1 || age > 100)
                {
                    lblMessage.Text = "Enter a valid age between 1 and 100.";
                    e.Cancel = true;
                    return;
                }

                // Update using Entity Framework
                using (var context = new StudentManagementContext())
                {
                    var student = context.Students
                        .FirstOrDefault(s => s.StudentId == studentId);

                    if (student == null)
                    {
                        lblMessage.Text = "Student not found.";
                        e.Cancel = true;
                        return;
                    }

                    student.StudentName = studentName;
                    student.Email = email;
                    student.Age = age;

                    context.SaveChanges();
                }

                // Exit edit mode
                gvStudents.EditIndex = -1;

                // Reload data
                LoadStudents();

                lblMessage.Text = "Student updated successfully.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Student update failed: " + ex.ToString()
                );

                e.Cancel = true;

                lblMessage.Text =
                    "Unable to update student. Please check the application log.";
            }
        }

        protected void gvStudents_RowDeleting(
    object sender,
    GridViewDeleteEventArgs e)
        {
            try
            {
                // Step 1: Get Student ID from GridView DataKeys
                int studentId = Convert.ToInt32(
                    gvStudents.DataKeys[e.RowIndex].Value
                );

                // Step 2: Create EF6 database context
                using (var context = new StudentManagementContext())
                {
                    // Step 3: Find student using primary key
                    var student = context.Students.Find(studentId);

                    // Step 4: Check whether student exists
                    if (student == null)
                    {
                        lblMessage.Text = "Student not found.";
                        return;
                    }

                    // Step 5: Mark student for deletion
                    context.Students.Remove(student);

                    // Step 6: Execute DELETE command
                    context.SaveChanges();
                }

                // Step 7: Exit edit mode if necessary
                gvStudents.EditIndex = -1;

                // Step 8: Reload GridView
                LoadStudents();

                lblMessage.Text = "Student deleted successfully.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Student deletion failed: " + ex.ToString()
                );

                lblMessage.Text =
                    "Unable to delete student. Please check the application log.";
            }
        }




        private void LoadStudents()
        {
            try
            {
                using (var context = new StudentManagementContext())
                {
                    var students = context.Students
                        .Select(s => new
                        {
                            StudentId = s.StudentId,
                            StudentName = s.StudentName,
                            Email = s.Email,
                            Age = s.Age,
                            DepartmentName = s.Department.DepartmentName
                        })
                        .OrderBy(s => s.StudentName)
                        .ToList();

                    gvStudents.DataSource = students;

                    gvStudents.DataBind();

                    lblMessage.Text =
                        "Total students: " + students.Count;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Loading students failed: " + ex.ToString()
                );

                lblMessage.Text = "Unable to load students.";
            }
        }
    }
}