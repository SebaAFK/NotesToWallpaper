using System.Runtime.InteropServices;

namespace Ramadan2026
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(
    int uAction, int uParam, string lpvParam, int fuWinIni);

        private static void SetWallpaper(string path)
        {
            const int SPI_SETDESKWALLPAPER = 20;
            const int SPIF_UPDATEINIFILE = 0x01;
            const int SPIF_SENDWININICHANGE = 0x02;

            SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, path,
                SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
        }

 

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.Exitbtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.greenbtn = new System.Windows.Forms.Button();
            this.yellowbtn = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.TextColorbtn = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.Framebtn = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.FontSize = new System.Windows.Forms.NumericUpDown();
            this.Colorsbtn = new System.Windows.Forms.Button();
            this.FrameColorPicker = new System.Windows.Forms.ColorDialog();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FontSize)).BeginInit();
            this.SuspendLayout();
            // 
            // Exitbtn
            // 
            this.Exitbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(81)))), ((int)(((byte)(75)))));
            this.Exitbtn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Exitbtn.FlatAppearance.BorderSize = 2;
            resources.ApplyResources(this.Exitbtn, "Exitbtn");
            this.Exitbtn.ForeColor = System.Drawing.Color.White;
            this.Exitbtn.Name = "Exitbtn";
            this.Exitbtn.UseVisualStyleBackColor = false;
            this.Exitbtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(61)))), ((int)(((byte)(62)))));
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.greenbtn);
            this.panel1.Controls.Add(this.Exitbtn);
            this.panel1.Controls.Add(this.yellowbtn);
            this.panel1.Name = "panel1";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // greenbtn
            // 
            this.greenbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(203)))), ((int)(((byte)(67)))));
            this.greenbtn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.greenbtn.FlatAppearance.BorderSize = 2;
            resources.ApplyResources(this.greenbtn, "greenbtn");
            this.greenbtn.ForeColor = System.Drawing.Color.White;
            this.greenbtn.Name = "greenbtn";
            this.greenbtn.UseVisualStyleBackColor = false;
            this.greenbtn.Click += new System.EventHandler(this.greenbtn_Click);
            // 
            // yellowbtn
            // 
            this.yellowbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(189)))), ((int)(((byte)(69)))));
            this.yellowbtn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.yellowbtn.FlatAppearance.BorderSize = 2;
            resources.ApplyResources(this.yellowbtn, "yellowbtn");
            this.yellowbtn.ForeColor = System.Drawing.Color.White;
            this.yellowbtn.Name = "yellowbtn";
            this.yellowbtn.UseVisualStyleBackColor = false;
            this.yellowbtn.Click += new System.EventHandler(this.yellowbtn_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.textBox1, "textBox1");
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Name = "textBox1";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(61)))), ((int)(((byte)(62)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatAppearance.BorderSize = 3;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panel2.Controls.Add(this.TextColorbtn);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.Framebtn);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.FontSize);
            this.panel2.Controls.Add(this.Colorsbtn);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // TextColorbtn
            // 
            this.TextColorbtn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.TextColorbtn.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.TextColorbtn, "TextColorbtn");
            this.TextColorbtn.Name = "TextColorbtn";
            this.TextColorbtn.UseVisualStyleBackColor = true;
            this.TextColorbtn.Click += new System.EventHandler(this.TextColorbtn_Click);
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Framebtn
            // 
            this.Framebtn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Framebtn.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.Framebtn, "Framebtn");
            this.Framebtn.Name = "Framebtn";
            this.Framebtn.UseVisualStyleBackColor = true;
            this.Framebtn.Click += new System.EventHandler(this.Framebtn_Click);
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // FontSize
            // 
            this.FontSize.BackColor = System.Drawing.Color.LightGray;
            this.FontSize.DecimalPlaces = 2;
            resources.ApplyResources(this.FontSize, "FontSize");
            this.FontSize.ForeColor = System.Drawing.Color.Black;
            this.FontSize.Name = "FontSize";
            this.FontSize.Value = new decimal(new int[] {
            2175,
            0,
            0,
            131072});
            this.FontSize.ValueChanged += new System.EventHandler(this.FontSize_ValueChanged);
            this.FontSize.Paint += new System.Windows.Forms.PaintEventHandler(this.FontSize_Paint_1);
            // 
            // Colorsbtn
            // 
            this.Colorsbtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.Colorsbtn.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.Colorsbtn, "Colorsbtn");
            this.Colorsbtn.Name = "Colorsbtn";
            this.Colorsbtn.UseVisualStyleBackColor = true;
            this.Colorsbtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing_1);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FontSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button Exitbtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button greenbtn;
        private System.Windows.Forms.Button yellowbtn;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button Colorsbtn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.NumericUpDown FontSize;
        private System.Windows.Forms.ColorDialog FrameColorPicker;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button Framebtn;
        private System.Windows.Forms.Button TextColorbtn;
        private System.Windows.Forms.Button button2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}

