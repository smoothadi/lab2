using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace InsertDataGridView
{
    public partial class Form1 : Form
    {
        SQLiteConnection con = new SQLiteConnection("Data Source=student.db");

        public Form1()
        {
            InitializeComponent();
            con.Open();
            new SQLiteCommand("CREATE TABLE IF NOT EXISTS " +
                "Students(Id INTEGER PRIMARY KEY, Name TEXT, Age INTEGER)",
                con).ExecuteNonQuery();
            ShowData();
        }

        void ShowData()
        {
            DataTable dt = new DataTable();
            new SQLiteDataAdapter("SELECT * FROM Students", con).Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                var cmd = new SQLiteCommand("INSERT INTO Students VALUES(@id, @name, @age)", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@age", int.Parse(txtAge.Text));
                cmd.ExecuteNonQuery();
                ShowData();
                MessageBox.Show("Record inserted");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
