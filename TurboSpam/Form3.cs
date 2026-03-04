using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace TurboSpam
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://sdini.site",
                UseShellExecute = true
            });
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/X96A33/TurboSpam",
                UseShellExecute = true
            });
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            //groupBox1.Text = "TurboSpam Version " + Application.ProductVersion;
        }
    }
}
