using System;
using System.Data;
using System.Windows.Forms;

namespace LoginForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "admin" && txtPass.Text == "1234")
                MessageBox.Show("Login Successful!");
            else
                MessageBox.Show("Invalid username or password");
        }
    }
}
