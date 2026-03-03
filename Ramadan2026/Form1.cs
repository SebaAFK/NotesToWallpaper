using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Data.SqlTypes;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
namespace Ramadan2026
{
    public partial class Form1 : Form
    {
        private Color numericBorderColor = Color.Black;

        private Color borderColor = Color.Black;
        [DefaultValue(typeof(Color), "0,0,255")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                if (borderColor != value)
                {
                    borderColor = value;
                    Invalidate();
                }
            }
        }



        private Color selectedBackgroundColor = Color.Black;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
            this.ActiveControl = null;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.Font = new Font("Lucida Console", (float)FontSize.Value);

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Rectangle bounds = this.Bounds; //Get the form size and location

            Bitmap formImage = new Bitmap(bounds.Width, bounds.Height); //Creates an image with same size as form

            //using -> ensures that the Graphics object is properly disposed of after use, preventing memory leaks and ensuring efficient resource management.
            using (Graphics g = Graphics.FromImage(formImage)) //creates Graphics object from the bitmap to draw on it
            {
                //bounds.Location → where to start copying from screen (form position)

                //Point.Empty → paste starting at(0, 0) inside the bitmap

                //bounds.Size → how much area to copy

                //So this line means: “Take a screenshot of the form’s area from the screen and paste it into formImage.”

                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size); //Copy the form from screen
            }
            //Screen size
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            Bitmap finalImage = new Bitmap(screenWidth, screenHeight); //Now we create a new blank image the size of the entire screen.

            using (Graphics g = Graphics.FromImage(finalImage)) // Now g draws on finalImage
            {
                g.Clear(Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))); //Fill background with random color

                //Calculate center position
                int x = (screenWidth - formImage.Width) / 2;
                int y = (screenHeight - formImage.Height) / 2;

                g.DrawImage(formImage, x, y);//Draw form image onto wallpaper
            }
            //Save the wallpaper
            string path = Path.Combine( //Safely builds file path.
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),//Get the path to the user’s Documents folder
                "wallpaper.png");

            if (File.Exists(path))//Delete old wallpaper if exists
                File.Delete(path);

            finalImage.Save(path, ImageFormat.Png); //Save the new wallpaper as a PNG file in the Documents folder

            SetWallpaper(path); //Set it as system wallpaper

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ActiveControl = panel1;
            textBox1.Text = Properties.Settings.Default.LastNote;
            if (File.Exists("data.txt"))
            {
                textBox1.Text = File.ReadAllText("data.txt");
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void greenbtn_Click(object sender, EventArgs e)
        {
            Rectangle bounds = this.Bounds;

            Bitmap formImage = new Bitmap(bounds.Width, bounds.Height);

            using (Graphics g = Graphics.FromImage(formImage))
            {
                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            }

            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            Bitmap finalImage = new Bitmap(screenWidth, screenHeight);

            using (Graphics g = Graphics.FromImage(finalImage))
            {
                g.Clear(Color.Black); // background

                int x = (screenWidth - formImage.Width) / 2;
                int y = (screenHeight - formImage.Height) / 2;

                g.DrawImage(formImage, x, y);
            }

            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "wallpaper.png");

            if (File.Exists(path))
                File.Delete(path);

            finalImage.Save(path, ImageFormat.Png);

            SetWallpaper(path);

        }

        private void yellowbtn_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                selectedBackgroundColor = colorDialog1.Color;


                //  this.Refresh();
                //  Application.DoEvents();
                System.Threading.Thread.Sleep(200);

                Rectangle bounds = this.Bounds;

                Bitmap formImage = new Bitmap(bounds.Width, bounds.Height);

                using (Graphics g = Graphics.FromImage(formImage))
                {
                    g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
                }

                int screenWidth = Screen.PrimaryScreen.Bounds.Width;
                int screenHeight = Screen.PrimaryScreen.Bounds.Height;

                Bitmap finalImage = new Bitmap(screenWidth, screenHeight);

                using (Graphics g = Graphics.FromImage(finalImage))
                {
                    g.Clear(selectedBackgroundColor);

                    int x = (screenWidth - formImage.Width) / 2;
                    int y = (screenHeight - formImage.Height) / 2;

                    g.DrawImage(formImage, x, y);
                }

                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "wallpaper.png");

                if (File.Exists(path))
                    File.Delete(path);

                finalImage.Save(path, ImageFormat.Png);

                SetWallpaper(path);
            }

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void FontSize_ValueChanged(object sender, EventArgs e)
        {

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (FontSize.BorderStyle != BorderStyle.None)
            {
                using (var pen = new Pen(BorderColor, 1))
                    e.Graphics.DrawRectangle(pen,
                        ClientRectangle.Left, ClientRectangle.Top,
                        ClientRectangle.Width - 1, ClientRectangle.Height - 1);
            }

        }

        private void FontSize_Paint_1(object sender, PaintEventArgs e)
        {
            var c = (NumericUpDown)sender;
            ControlPaint.DrawBorder(e.Graphics, c.ClientRectangle,
                Color.Black, ButtonBorderStyle.Solid);
            var r = new Rectangle(1, 1, c.Width - 2, c.Height - 2);
            e.Graphics.SetClip(r);
        }

        private void TextColorbtn_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                textBox1.ForeColor = colorDialog1.Color;
            }
        }

        private void Framebtn_Click(object sender, EventArgs e)
        {
            DialogResult result = FrameColorPicker.ShowDialog();
            if (result == DialogResult.OK)
            {
                BorderColor = FrameColorPicker.Color;
                
                this.Refresh();

            }
        }

        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.LastNote = textBox1.Text;
            Properties.Settings.Default.Save();
        }
    }

}