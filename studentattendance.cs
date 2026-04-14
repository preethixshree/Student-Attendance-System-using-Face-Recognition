using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SAS
{
    public partial class studentattendance : Form
    {
        public studentattendance()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }



        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False"))
                {
                    con.Open();
                    string query = "SELECT regid, name, date, time, status FROM attendance";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (textBox1.Text.Trim() != "")
                    {
                        
                        query += " WHERE regid = @regid";
                        cmd.Parameters.AddWithValue("@regid", textBox1.Text.Trim());
                    }
                    else if (comboBox1.SelectedIndex >= 0)
                    {
                        int month = comboBox1.SelectedIndex + 1; 
                        int year = DateTime.Now.Year; 
                        query += " WHERE MONTH(date) = @month AND YEAR(date) = @year";
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);
                    }
                    else
                    {
                        query += " WHERE CAST(date AS DATE) = @date";
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                    }

                    cmd.CommandText = query;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    using (ClosedXML.Excel.XLWorkbook wb = new ClosedXML.Excel.XLWorkbook())
                    {
                        DataTable dt = new DataTable();

                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            dt.Columns.Add(col.HeaderText);
                        }

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                DataRow dr = dt.NewRow();
                                for (int i = 0; i < row.Cells.Count; i++)
                                {
                                    dr[i] = row.Cells[i].Value?.ToString();
                                }
                                dt.Rows.Add(dr);
                            }
                        }

                        string excelPath = @"C:\Users\PREETHI SHREE\Downloads\Attendance\AttendanceSheet.xlsx";
                        wb.Worksheets.Add(dt, "Attendance");
                        wb.SaveAs(excelPath);

                        MessageBox.Show("Excel exported successfully at:\n" + excelPath);
                    }
                }
                else
                {
                    MessageBox.Show("No data to export!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting Excel: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                
                    string updateQry = "UPDATE stafflogin SET logouttime=@logouttime WHERE stid=@stid AND logouttime IS NULL";
                    using (SqlCommand cmd = new SqlCommand(updateQry, con))
                    {
                        cmd.Parameters.AddWithValue("@logouttime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@stid", Form1.LoggedInUser.Staffid);

                        if (con.State != ConnectionState.Open)
                            con.Open();

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating logout time: " + ex.Message);
            }

            this.Close();
            Form1 f = new Form1();
            f.Show();

        }
    }
}
