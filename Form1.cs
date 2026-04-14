using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SAS
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");
        
        public Form1()
        {
            InitializeComponent();
        }
        public static class LoggedInUser
        {
            public static int Sid { get; set; }
            public static int Staffid { get; set; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!radioButton1.Checked && !radioButton2.Checked)
                {
                    MessageBox.Show("Please select Student or Staff.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string tableName = "";
                string idColumn = "";
                string tusername = "";
                string tpassword = "";
                Form dashboardForm = null;

                if (radioButton1.Checked)
                {
                    tableName = "signup";
                    idColumn = "sid";
                    tusername = "username";
                    tpassword = "password";
                    dashboardForm = new StudentDashboard();
                }
                else if (radioButton2.Checked)
                {
                    tableName = "staffsignup";
                    idColumn = "stid";
                    tusername = "stusername";
                    tpassword = "stpassword";
                    dashboardForm = new studentattendance();
                }

                string qry = $"SELECT {idColumn} FROM {tableName} WHERE {tusername}=@username AND {tpassword}=@password";
                SqlDataAdapter sda = new SqlDataAdapter(qry, conn);
                sda.SelectCommand.Parameters.AddWithValue("@username", textBox1.Text);
                sda.SelectCommand.Parameters.AddWithValue("@password", textBox2.Text);

                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count == 1)
                {
                    int id = Convert.ToInt32(dt.Rows[0][idColumn]);

                    if (radioButton1.Checked)
                        Form1.LoggedInUser.Sid = id;
                    else
                        Form1.LoggedInUser.Staffid = id;

                    string insertLogin = radioButton1.Checked
                                         ? "INSERT INTO login(sid, logintime) VALUES(@id, @logintime)"
                                         : "INSERT INTO stafflogin(stid, logintime) VALUES(@id, @logintime)";

                    using (SqlCommand cmd = new SqlCommand(insertLogin, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@logintime", DateTime.Now);

                        if (conn.State != ConnectionState.Open)
                            conn.Open();

                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dashboardForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

           

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
            checkBox1.Checked = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0'; 
            }
            else
            {
                textBox2.PasswordChar = '*';  
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            
        }

        private void panAndZoomPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Hide();
            signup s = new signup();
            s.Show();
        }
    }
}
