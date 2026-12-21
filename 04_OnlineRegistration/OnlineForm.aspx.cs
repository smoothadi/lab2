using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineRegistration
{
    public partial class OnlineForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "") { lblMsg.Text = "Enter name"; return; }
            if (txtPass.Text != txtConfirm.Text)
            {
                lblMsg.Text = "Passwords do not match";
                return;
            }
            DataTable dt = ViewState["users"] as DataTable;
            if (dt == null)
            {
                dt = new DataTable("Users");
                dt.Columns.Add("Name");
                dt.Columns.Add("Contact");
                dt.Columns.Add("City");
            }
            dt.Rows.Add(txtName.Text, txtContact.Text, txtCity.Text);
            ViewState["users"] = dt;
            gvUsers.DataSource = dt;
            gvUsers.DataBind();
            lblMsg.Text = "Registration successful!";
        }
    }
}
