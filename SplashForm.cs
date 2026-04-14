using System;
using System.Windows.Forms;
using System.Drawing;
namespace SAS
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }
        private void SplashForm_Load(object sender, EventArgs e)
        {
            label1.Text = "Loading... Please wait";

            pictureBox1.Image = Image.FromFile("C:\\Users\\PREETHI SHREE\\Downloads\\Icon1.ico"); 
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            timer1 = new Timer();
            timer1.Interval = 5000; 
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            Form1 main = new Form1(); 
            main.Show();
            this.Hide(); 
        }
        private void pictureBox1_Click(object sender , EventArgs e)
        {

        }
    }
}
