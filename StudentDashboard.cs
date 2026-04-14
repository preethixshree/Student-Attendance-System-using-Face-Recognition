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
    public partial class StudentDashboard : Form
    {
        public StudentDashboard()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");

        private void button2_Click(object sender, EventArgs e)
        {
            markattend m = new markattend();
            m.Show();
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            viewattend v = new viewattend();
            v.Show();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reg r = new Reg();
            r.Show();
            
        }

       

        private void logoutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            
            try
            {
                string qry = "UPDATE login SET logouttime = @l WHERE sid = @sid AND logouttime IS NULL";
                using (SqlCommand cmd = new SqlCommand(qry, conn))
                {
                    cmd.Parameters.AddWithValue("@l", DateTime.Now); 
                    cmd.Parameters.AddWithValue("@sid", LoggedInUser.Sid); 

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            this.Close();
            Form1 f = new Form1();
            f.Show();
        }


    }
}

