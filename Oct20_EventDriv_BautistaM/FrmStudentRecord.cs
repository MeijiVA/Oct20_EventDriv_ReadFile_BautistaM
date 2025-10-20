using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Oct20_EventDriv_BautistaM
{
    public partial class FrmStudentRecord : Form
    {
        public FrmStudentRecord()
        {
            InitializeComponent();
        }

        private void FrmStudentRecord_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void FrmStudentRecord_MouseMove(object sender, MouseEventArgs e)
        {

        }

        public Point mouseLoc;
        public Point bottleMouse;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLoc = new Point(-e.X, -e.Y);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)//checks if left mouse button is held or pressed : D
            {
                Point mousePose = Control.MousePosition;//point var of mouse cursor from topleft corner of sccreen
                mousePose.Offset(mouseLoc.X, mouseLoc.Y);//translates point depending on the location of mouseLoc
                Location = mousePose;//forms location is moved depending on the location of the point variable 
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public string path;
        private string GetPath()
        {
            openFileDialog1.InitialDirectory = System.IO.Path.GetDirectoryName(Application.ExecutablePath);
            openFileDialog1.Title = "Browse Text Files";
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.ShowDialog();
            String p = openFileDialog1.FileName;
            return p;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
           this.path = GetPath();
            MessageBox.Show("Data Inserted.");
        }

        private void DisplayToList(string path)
        {
            try
            {
                lvShowText.Clear();
                using (StreamReader sr = File.OpenText(path))
                {
                    string _getText = "";
                    while ((_getText = sr.ReadLine()) != null)
                    {
                        Console.WriteLine(_getText);
                        lvShowText.Items.Add(_getText);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        private void Upload_Click(object sender, EventArgs e)
        {
            DisplayToList(this.path);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FrmRegistration frm = new FrmRegistration();
            this.Hide();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                this.Show();
            }
        }
    }
}
