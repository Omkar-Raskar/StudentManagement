using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagement.Web
{
    public partial class _Default : Page
    {

        protected void Page_Init(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("1. Page_Init");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(
                "2. Page_Load. IsPostBack = " + IsPostBack
            );

            if (ViewState["StudentName"] != null)
            {
                string name = ViewState["StudentName"].ToString();

                System.Diagnostics.Debug.WriteLine(name);
            }

            if (!IsPostBack)
            {
                hfStudentId.Value = "101";
                HttpCookie themeCookie =
            Request.Cookies["StudentTheme"];

                if (themeCookie != null)
                {
                    string theme = themeCookie.Value;

                    System.Diagnostics.Debug.WriteLine(theme);
                }
            }
        }

        protected void btnSaveSession_Click(object sender, EventArgs e)
        {
            Session["StudentId"] = 101;
            Session["StudentName"] = "Omkar";

            Response.Redirect("StudentDetails.aspx");
        }

        protected void btnOpenStudent_Click(object sender, EventArgs e)
        {
            int studentId = 101;

            Response.Redirect(
                "StudentDetails.aspx?id=" + studentId
            );
        }

        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            Server.Transfer("StudentDetails.aspx");
        }

        protected void btnOpenDetails_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentDetails.aspx");
        }


        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Step 1: Get student name
            string studentName = txtStudentName.Text;

            // Step 2: Get email
            string email = txtEmail.Text;

            // Step 3: Get selected department
            string department = ddlDepartment.SelectedValue;

            // Step 4: Get selected gender
            string gender = "";

            if (rbMale.Checked)
            {
                gender = "Male";
            }
            else if (rbFemale.Checked)
            {
                gender = "Female";
            }

            // Step 5: Check terms and conditions
            bool acceptedTerms = chkTerms.Checked;

            // Step 6: Display registration details
            lblResult.Text =
                "Student Name: " + Server.HtmlEncode(studentName) +
                "<br/>Email: " + Server.HtmlEncode(email) +
                "<br/>Department: " + Server.HtmlEncode(department) +
                "<br/>Gender: " + Server.HtmlEncode(gender) +
                "<br/>Terms Accepted: " + acceptedTerms;
        }

        protected void ddlDepartment_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {

            System.Diagnostics.Debug.WriteLine(
        "3. Department SelectedIndexChanged"
    );

            lblResult.Text =
                "Selected Department: " + ddlDepartment.SelectedItem.Text;
            // Get selected department
            string department = ddlDepartment.SelectedValue;

            // Clear previous courses
            ddlCourse.Items.Clear();

            // Add default option
            ddlCourse.Items.Add(
                new ListItem("Select Course", "")
            );

            // Check selected department
            if (department == "CE")
            {
                ddlCourse.Items.Add(
                    new ListItem("C# Programming", "CSHARP")
                );

                ddlCourse.Items.Add(
                    new ListItem("Java Programming", "JAVA")
                );

                ddlCourse.Items.Add(
                    new ListItem("Data Structures", "DS")
                );
            }
            else if (department == "IT")
            {
                ddlCourse.Items.Add(
                    new ListItem("Web Development", "WEB")
                );

                ddlCourse.Items.Add(
                    new ListItem("Cloud Computing", "CLOUD")
                );

                ddlCourse.Items.Add(
                    new ListItem("Cyber Security", "CYBER")
                );
            }
            else if (department == "ME")
            {
                ddlCourse.Items.Add(
                    new ListItem("Thermodynamics", "THERMO")
                );

                ddlCourse.Items.Add(
                    new ListItem("Manufacturing Technology", "MANU")
                );
            }
            else if (department == "CV")
            {
                ddlCourse.Items.Add(
                    new ListItem("Structural Engineering", "STRUCT")
                );

                ddlCourse.Items.Add(
                    new ListItem("Surveying", "SURVEY")
                );
            }

            lblResult.Text =
                "Selected Department: " +
                Server.HtmlEncode(ddlDepartment.SelectedItem.Text);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("4. Button Click");

            string studentId = hfStudentId.Value;

            lblResult.Text = "Student ID: " +
                Server.HtmlEncode(studentId);

            ViewState["StudentName"] = txtStudentName.Text;

            lblResult.Text =
                "Student name saved in ViewState: " +
                Server.HtmlEncode(ViewState["StudentName"].ToString());

            lblResult.Text =
                "Student Name: " + Server.HtmlEncode(txtStudentName.Text) +
                "<br/>Department: " +
                Server.HtmlEncode(ddlDepartment.SelectedItem.Text);
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("5. Page_PreRender");
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("6. Page_Unload");
        }

        protected void txtStudentName_TextChanged(
    object sender,
    EventArgs e)
        {
            lblNameResult.Text =
                "Student name changed to: " +
                Server.HtmlEncode(txtStudentName.Text);
        }

        protected void chkTerms_CheckedChanged(
    object sender,
    EventArgs e)
        {
            if (chkTerms.Checked)
            {
                lblTermsResult.Text =
                    "You have accepted the terms.";
            }
            else
            {
                lblTermsResult.Text =
                    "You have not accepted the terms.";
            }
        }

        protected void btnSaveTheme_Click(object sender, EventArgs e)
        {
            HttpCookie themeCookie =
                new HttpCookie("StudentTheme");

            themeCookie.Value = "Dark";

            themeCookie.Expires =
                DateTime.Now.AddDays(7);

            themeCookie.HttpOnly = true;

            themeCookie.Secure = Request.IsSecureConnection;

            Response.Cookies.Add(themeCookie);
        }
    }
}