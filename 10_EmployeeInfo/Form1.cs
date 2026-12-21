using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace EmployeeInfo
{
    public partial class Form1 : Form
    {
        SQLiteConnection con = new SQLiteConnection("Data Source=employee.db");

        public Form1()
        {
            InitializeComponent();
            con.Open();
            // sample data, so that the database already exists
            new SQLiteCommand("CREATE TABLE IF NOT EXISTS " +
                "Employee(Id INTEGER PRIMARY KEY, Name TEXT, Dept TEXT, Salary INTEGER)",
                con).ExecuteNonQuery();
            new SQLiteCommand("INSERT OR IGNORE INTO Employee " +
                "VALUES(1,'Ravi','HR',30000),(2,'Priya','IT',45000)",
                con).ExecuteNonQuery();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            var cmd = new SQLiteCommand("SELECT * FROM Employee WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", txtId.Text);
            SQLiteDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtName.Text = dr["Name"].ToString();
                txtDept.Text = dr["Dept"].ToString();
                txtSalary.Text = dr["Salary"].ToString();
            }
            else
                MessageBox.Show("Employee not found");
            dr.Close();
        }
    }
}
