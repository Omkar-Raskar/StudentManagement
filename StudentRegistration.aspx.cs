
using System;
using System.Linq;
using StudentManagement.Web.Data;
using StudentManagement.Web.Models;

namespace StudentManagement.Web
{
    public partial class StudentRegistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void cvAge_ServerValidate(
            object source,
            System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            int age;

            bool isNumber = int.TryParse(args.Value, out age);

            args.IsValid = isNumber && age >= 18;
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Step 1: Check validation
            if (!Page.IsValid)
            {
                return;
            }

            // Step 2: Create Student object
            Student student = new Student
            {
                StudentName = txtStudentName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Age = Convert.ToInt32(txtAge.Text),
                DepartmentId = Convert.ToInt32(
                    ddlDepartment.SelectedValue)
            };

            try
            {
                // Step 3: Create database context
                using (StudentManagementContext context =
                    new StudentManagementContext())
                {
                    // Step 4: Add student to EF6 tracking
                    context.Students.Add(student);

                    // Step 5: Save to SQL Server
                    context.SaveChanges();
                }

                // Step 6: Display success
                lblResult.ForeColor =
                    System.Drawing.Color.Green;

                lblResult.Text =
                    "Student registered successfully. Student ID: "
                    + student.StudentId;

                // Step 7: Clear the form
                ClearForm();
            }
            catch (Exception ex)
            {

                lblResult.Text = Server.HtmlEncode(
       ex.Message + " | Inner Error: " + ex.InnerException?.Message
   );

                System.Diagnostics.Trace.TraceError(ex.ToString());
                //System.Diagnostics.Trace.TraceError(
                //    "Student registration failed: " + ex);

                //lblResult.ForeColor =
                //    System.Drawing.Color.Red;


                //lblResult.Text =
                //    "Unable to register student. Please try again.";
            }
        }

        private void ClearForm()
        {
            txtStudentName.Text = "";
            txtEmail.Text = "";
            txtConfirmEmail.Text = "";
            txtAge.Text = "";
            ddlDepartment.SelectedIndex = 0;
        }
    }
}
