using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineExam
{
    public partial class Exam : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null) Response.Redirect("Login.aspx");
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int score = 0;
            if (q1.SelectedValue == "4") score++;
            if (q2.SelectedValue == "Paris") score++;
            lblResult.Text = "Your score is " + score + " out of 2";
        }
    }
}
