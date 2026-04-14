using AForge.Video;
using AForge.Video.DirectShow;
using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static SAS.Form1;

namespace SAS
{
    public partial class Reg : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False");

        private FilterInfoCollection capturedevice;
        private VideoCaptureDevice finalframe;
        private Rectangle lastDetectedFace = Rectangle.Empty;


        public Reg()
        {
            InitializeComponent();
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(this.ClientSize.Width, 850);

        }

        private void Reg_Load(object sender, EventArgs e)
        {
            capturedevice = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo dev in capturedevice)
                comboBox1.Items.Add(dev.Name);

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            finalframe = new VideoCaptureDevice();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            finalframe = new VideoCaptureDevice(capturedevice[comboBox1.SelectedIndex].MonikerString);
            finalframe.NewFrame += FinalFrame_NewFrame;
            finalframe.Start();
        }

        private void FinalFrame_NewFrame(object sender, NewFrameEventArgs e)
        {
            Bitmap bmp = (Bitmap)e.Frame.Clone();
            Image<Bgr, byte> frame = bmp.ToImage<Bgr, byte>();
            CvInvoke.Flip(frame, frame, Emgu.CV.CvEnum.FlipType.Horizontal);
            Image<Gray, byte> gray = frame.Convert<Gray, byte>();

            var faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            var faces = faceCascade.DetectMultiScale(gray, 1.1, 4, Size.Empty);

            if (faces.Length > 0)
            {
                
                lastDetectedFace = faces[0];
                frame.Draw(lastDetectedFace, new Bgr(Color.Red), 2); 
            }
            else
            {
                lastDetectedFace = Rectangle.Empty;
            }

            if (pictureBox1.InvokeRequired)
                pictureBox1.BeginInvoke(new MethodInvoker(() => pictureBox1.Image = frame.ToBitmap()));
            else
                pictureBox1.Image = frame.ToBitmap();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("No camera frame available.");
                return;
            }

            if (lastDetectedFace == Rectangle.Empty)
            {
                MessageBox.Show("No face detected in the frame.");
                return;
            }

            Bitmap fullFrame = new Bitmap(pictureBox1.Image);

            Bitmap faceBmp = new Bitmap(lastDetectedFace.Width, lastDetectedFace.Height);
            using (Graphics g = Graphics.FromImage(faceBmp))
            {
                g.DrawImage(fullFrame, new Rectangle(0, 0, faceBmp.Width, faceBmp.Height),
                    lastDetectedFace, GraphicsUnit.Pixel);
            }

            pictureBox2.Image = faceBmp;
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("Please capture an image before registering.");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int regid))
            {
                MessageBox.Show("Invalid Registration ID.");
                return;
            }

            string name = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.");
                return;
            }

            Bitmap faceBmp = CropFaceFromImage((Bitmap)pictureBox2.Image);
            if (faceBmp == null)
            {
                MessageBox.Show("No face detected. Please capture again.");
                return;
            }

            byte[] imgBytes = ImageToBytes(faceBmp);

            try
            {

                string qry = "INSERT INTO registered(sid,regid,name,image) VALUES (@sid,@regid,@name,@image)";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("@sid", LoggedInUser.Sid);
                cmd.Parameters.AddWithValue("@regid", regid);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@image", imgBytes);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private Bitmap CropFaceFromImage(Bitmap bmp)
        {
            Image<Gray, byte> grayImg = bmp.ToImage<Gray, byte>();
            var faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            var faces = faceCascade.DetectMultiScale(grayImg, 1.1, 4, Size.Empty);

            if (faces.Length == 0)
                return null;

            var face = grayImg.Copy(faces[0]).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);
            return face.ToBitmap();
        }

        private byte[] ImageToBytes(Bitmap bmp)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }
        private void label3_Click(object sender,EventArgs e) { }
        private void Reg_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (finalframe.IsRunning)
                finalframe.Stop();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
