using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagement.Web.UserControls
{
    public partial class MessagePanel : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void ShowSuccess(string message)
        {
            pnlMessage.Visible = true;

            pnlMessage.BackColor = Color.LightGreen;

            lblMessage.Text = Server.HtmlEncode(message);
        }

        public void ShowError(string message)
        {
            pnlMessage.Visible = true;

            pnlMessage.BackColor = Color.LightPink;

            lblMessage.Text = Server.HtmlEncode(message);
        }

        public void ShowInfo(string message)
        {
            pnlMessage.Visible = true;

            pnlMessage.BackColor = Color.LightBlue;

            lblMessage.Text = Server.HtmlEncode(message);
        }

        public void Hide()
        {
            pnlMessage.Visible = false;
        }
    }
}