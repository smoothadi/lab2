using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineExam
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "student" && txtPass.Text == "1234")
            {
                Session["user"] = txtUser.Text;
                Response.Redirect("Exam.aspx");
            }
            else
                lblMsg.Text = "Invalid login";
        }
    }
}
