using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SAS.Form1;

namespace SAS
{
    public partial class viewattend : Form
    {
        public viewattend()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");

        private void viewattend_Load(object sender, EventArgs e)
        {
            label4.Visible = label5.Visible = label6.Visible = label7.Visible =
 label8.Visible = label9.Visible = label10.Visible = label11.Visible = false;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string loggedInRegId = "";
            SqlCommand cmd = new SqlCommand();
            SqlDataReader reader = null;

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "SELECT regid FROM registered WHERE sid = @sid";
                cmd.Parameters.AddWithValue("@sid", LoggedInUser.Sid); 
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loggedInRegId = reader["regid"].ToString();
                }
                reader.Close();
                cmd.Parameters.Clear();
                if (string.IsNullOrEmpty(loggedInRegId))
                {
                    MessageBox.Show("Student not registered!");
                    return;
                }
                if (comboBox1.Enabled==true) 
                {
                    int selectedMonth = comboBox1.SelectedIndex + 1;

                    cmd.CommandText = "SELECT COUNT(DISTINCT CAST([date] AS DATE)) FROM attendance " +
                                      "WHERE MONTH([date]) = @month";
                    cmd.Parameters.AddWithValue("@month", selectedMonth);
                    int totalClasses = Convert.ToInt32(cmd.ExecuteScalar());

                    
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM attendance " +
                                      "WHERE regid = @regid AND MONTH([date]) = @month AND status='Present'";
                    cmd.Parameters.AddWithValue("@regid", loggedInRegId);
                    cmd.Parameters.AddWithValue("@month", selectedMonth);
                    int presentClasses = Convert.ToInt32(cmd.ExecuteScalar());

                    int absentClasses = totalClasses - presentClasses;
                    double percentage = totalClasses > 0 ? (presentClasses * 100.0) / totalClasses : 0;

                    label4.Visible = label5.Visible = label6.Visible = label7.Visible =
                    label8.Visible = label9.Visible = label10.Visible = label11.Visible = true;

                    label8.Text = $"{totalClasses}";
                    label9.Text = $"{presentClasses}";
                    label10.Text = $"{absentClasses}";
                    label11.Text = $"{percentage:F2}";

                    
                }
                else if (dateTimePicker1.Enabled==true) 
                {
                    label4.Visible = label5.Visible = label6.Visible = label7.Visible =
                    label8.Visible = label9.Visible = label10.Visible = label11.Visible = false;

                    DateTime selectedDate = dateTimePicker1.Value.Date;

                    cmd.CommandText = "SELECT * FROM attendance WHERE regid = @regid AND CAST([date] AS DATE)=@date";
                    cmd.Parameters.AddWithValue("@regid", loggedInRegId);
                    cmd.Parameters.AddWithValue("@date", selectedDate);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No attendance records found for selected date.");
                    }

                    da.Dispose();
                }
                else
                {
                    MessageBox.Show("Select either Month or Date (not both).");
                }

                cmd.Dispose();
                if (conn.State == ConnectionState.Open) conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.Enabled = true;    
            comboBox1.SelectedIndex = -1;
            comboBox1.Enabled = true;
            label4.Visible = label5.Visible = label6.Visible = label7.Visible =
label8.Visible = label9.Visible = label10.Visible = label11.Visible = false;

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = false;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
