using AForge.Video;
using AForge.Video.DirectShow;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
namespace SAS
{
    public partial class markattend : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=sasusingfr;Integrated Security=True;Encrypt=False"); // your connection string here

        private FilterInfoCollection capturedevice;
        private VideoCaptureDevice finalframe;

        private LBPHFaceRecognizer recognizer;
        private List<string> labelMapping;

        private HashSet<string> recognizedToday = new HashSet<string>();

        public markattend()
        {
            InitializeComponent();
        }

        private void markattend_Load(object sender, EventArgs e)
        {
            capturedevice = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo dev in capturedevice)
                comboBox1.Items.Add(dev.Name);

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            finalframe = new VideoCaptureDevice();

            LoadAndTrainRecognizer();
        }

        private void markattend_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (finalframe.IsRunning)
                finalframe.Stop();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            finalframe = new VideoCaptureDevice(capturedevice[comboBox1.SelectedIndex].MonikerString);
            finalframe.NewFrame += FinalFrame_NewFrame;
            finalframe.Start();
        }

        private void FinalFrame_NewFrame(object sender, NewFrameEventArgs e)
        {
            Bitmap bmp = (Bitmap)e.Frame.Clone();
            if (pictureBox1.InvokeRequired)
                pictureBox1.BeginInvoke(new MethodInvoker(() => pictureBox1.Image = bmp));
            else
                pictureBox1.Image = bmp;
        }

        private void LoadAndTrainRecognizer()
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT regid, name, image FROM registered", conn);
                SqlDataReader dr = cmd.ExecuteReader();

                List<Image<Gray, byte>> trainingImages = new List<Image<Gray, byte>>();
                labelMapping = new List<string>();

                while (dr.Read())
                {
                    byte[] imgBytes = (byte[])dr["image"];
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        Bitmap bmp = new Bitmap(ms);
                        Image<Gray, byte> grayImg = bmp.ToImage<Gray, byte>();
                        trainingImages.Add(grayImg);
                        labelMapping.Add(dr["regid"].ToString() + ":" + dr["name"].ToString());
                    }
                }

                dr.Close();
                conn.Close();

                if (trainingImages.Count == 0)
                {
                    MessageBox.Show("No registered faces found in database.");
                    return;
                }

                int[] labelsInt = Enumerable.Range(0, trainingImages.Count).ToArray();

                VectorOfMat trainingMats = new VectorOfMat();
                foreach (var img in trainingImages)
                    trainingMats.Push(img.Mat);

                VectorOfInt labelsVec = new VectorOfInt();
                labelsVec.Push(labelsInt);

                recognizer = new LBPHFaceRecognizer(1, 8, 8, 8, 120);
                recognizer.Train(trainingMats, labelsVec);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in training recognizer: " + ex.Message);
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("No camera frame available.");
                return;
            }

            Bitmap currentFrame = new Bitmap(pictureBox1.Image);

            Task.Run(() =>
            {
                Image<Bgr, byte> img = currentFrame.ToImage<Bgr, byte>();
                Image<Gray, byte> gray = img.Convert<Gray, byte>();

                CascadeClassifier faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
                CascadeClassifier eyeCascade = new CascadeClassifier("haarcascade_eye.xml");

                Rectangle[] faces = faceCascade.DetectMultiScale(gray, 1.1, 4, Size.Empty);

                
                foreach (var face in faces)
                {
                
                    Image<Gray, byte> faceImgGray = gray.Copy(face).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);

                    
                    Rectangle[] eyes = eyeCascade.DetectMultiScale(faceImgGray, 1.1, 4, Size.Empty);

                    if (eyes.Length >= 2) 
                    {
                        var result = recognizer.Predict(faceImgGray);

                        string nameToDraw = "Unknown";

                        if (result.Label != -1 && result.Distance < 140)
                        {
                            string[] info = labelMapping[result.Label].Split(':');
                            string regid = info[0];
                            string name = info[1];

                            nameToDraw = name;

                            if (!recognizedToday.Contains(regid))
                            {
                                recognizedToday.Add(regid);
                                this.Invoke(new Action(() =>
                                {
                                    textBox1.Text = regid;
                                    textBox2.Text = name;
                                    label7.Text = DateTime.Now.ToString("dd-MM-yyyy");
                                    label8.Text = DateTime.Now.ToString("HH:mm:ss");
                                    label9.Text = "Present";
                                }));
                            }
                        }
                        else
                        {
                            this.Invoke(new Action(() =>
                            {
                                textBox1.Text = "";
                                textBox2.Text = "";
                                label7.Text = "";
                                label8.Text = "";
                                label9.Text = "Not Registered";
                            }));
                        }

                    
                        img.Draw(face, new Bgr(Color.LightGreen), 2);
                        img.Draw(nameToDraw, new Point(face.X, face.Y - 10),
                                 Emgu.CV.CvEnum.FontFace.HersheyComplex, 0.8,
                                 nameToDraw == "Unknown" ? new Bgr(Color.Red) : new Bgr(Color.DarkGreen));
                    }
                    else
                    {
             
                        img.Draw(face, new Bgr(Color.Red), 2);
                        img.Draw("Invalid (No Eyes)", new Point(face.X, face.Y - 10),
                                 Emgu.CV.CvEnum.FontFace.HersheyComplex, 0.6,
                                 new Bgr(Color.Orange));
                    }
                }

                this.Invoke(new Action(() =>
                {
                    pictureBox1.Image = img.ToBitmap();
                }));
            });
        }


        private void button3_Click(object sender, EventArgs e)
        {
            string regid = textBox1.Text;
            string name = textBox2.Text;
            DateTime date = DateTime.Parse(label7.Text);
            TimeSpan time = TimeSpan.Parse(label8.Text);
            string status = label9.Text;


            if (string.IsNullOrEmpty(regid) || status.Contains("Not Registered")) return;

            if (regid != Form1.LoggedInUser.Sid.ToString())
            {
                MessageBox.Show("You can mark attendance only for your own account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM attendance WHERE regid=@regid AND CAST([date] AS DATE)=CAST(GETDATE() AS DATE)", conn);
                checkCmd.Parameters.AddWithValue("@regid", regid);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Attendance already marked for today!");
                    conn.Close();
                    return;
                }

                string query = "INSERT INTO attendance(regid,name,date,time,status) VALUES (@regid,@name,@date,@time,@status)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@regid", regid);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.Parameters.AddWithValue("@status", status);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Attendance Marked Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
    }
}
