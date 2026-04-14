using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SAS
{
    public partial class signup : Form
    {
        public signup()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");
        private void signup_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
            textBox3.PasswordChar = '*';
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Confirm Password is Invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string tableName = "";
                string idColumn = "";
                string getIdQry = "";
                string tusername = "";
                string tpassword = "";
                if (radioButton1.Checked)
                {
                    tableName = "signup";
                    idColumn = "sid";
                    tusername = "username";
                    tpassword = "password";
                    getIdQry = "SELECT ISNULL(MAX(sid),0)+1 FROM signup";
                }
                else if (radioButton2.Checked)
                {
                    tableName = "staffsignup";
                    idColumn = "stid";
                    tusername = "stusername";
                    tpassword = "stpassword";
                    getIdQry = "SELECT ISNULL(MAX(stid),0)+1 FROM staffsignup";
                }
                else
                {
                    MessageBox.Show("Please select Student or Staff.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SqlCommand cmdId = new SqlCommand(getIdQry, conn);
                int id = Convert.ToInt32(cmdId.ExecuteScalar());
                string insertQry = $"INSERT INTO {tableName} ({idColumn}, {tusername}, {tpassword}) VALUES (@id, @username, @password)";
                SqlCommand cmdInsert = new SqlCommand(insertQry, conn);
                cmdInsert.Parameters.AddWithValue("@id", id);
                cmdInsert.Parameters.AddWithValue("@username", username);
                cmdInsert.Parameters.AddWithValue("@password", password);
                cmdInsert.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show($"Signup Successful! Your ID is: {id}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label6_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f = new Form1();
            f.Show();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textBox2.PasswordChar = '\0';
            else
                textBox2.PasswordChar = '*';
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
                textBox3.PasswordChar = '\0';
            else
                textBox3.PasswordChar = '*';
        }
        private void label2_Click(object sender,EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox1.Focus();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }
    }
}
