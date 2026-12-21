using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EmployeeCRUD
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
            try
            {
                con.Open();
                new SqlCommand("IF DB_ID('EmpDB') IS NULL CREATE DATABASE EmpDB",
                    con).ExecuteNonQuery();
                con.ChangeDatabase("EmpDB");
                new SqlCommand("IF OBJECT_ID('Emp') IS NULL " +
                    "CREATE TABLE Emp(Id INT PRIMARY KEY, Name VARCHAR(50), Dept VARCHAR(50))",
                    con).ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void Run(string sql)    // used by all four buttons
        {
            try
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dept", txtDept.Text);
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT * FROM Emp", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Run("INSERT INTO Emp VALUES(@id, @name, @dept)");
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Run("UPDATE Emp SET Name=@name, Dept=@dept WHERE Id=@id");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Run("DELETE FROM Emp WHERE Id=@id");
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            Run("SELECT * FROM Emp");
        }
    }
}
