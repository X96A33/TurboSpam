using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TurboSpam
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if(int.Parse(textBox1.Text) > int.Parse(textBox2.Text))
            {
                label2.Text = "这不科学";
                label2.ForeColor = Color.Orange;
                label2.Visible = true;
                return;
            }
            if(textBox1.Text=="")
            {
                label2.Text = "不能留空";
                label2.ForeColor = Color.Red;
                label2.Visible = true;
                return;
            }
            if(textBox2.Text=="")
            {
                label2.Text = "不能留空";
                label2.ForeColor = Color.Red;
                label2.Visible = true;
                return;
            }
            if(textBox1.Text==textBox2.Text)
            {
                label2.Text = "这无意义";
                label2.ForeColor = Color.Red;
                label2.Visible = true;
                return;
            }
            if(textBox1.Text=="0")
            {
                label2.Text = "不能为零";
                label2.ForeColor = Color.Red;
                label2.Visible = true;
                return;
            }
            (this.Owner as Form1).rdmin = int.Parse(textBox1.Text);
            (this.Owner as Form1).rdmax = int.Parse(textBox2.Text);
            label2.Text = "保存成功";
            label2.ForeColor = Color.Green;
            label2.Visible = true;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Text = (this.Owner as Form1).rdmin.ToString();
            textBox2.Text = (this.Owner as Form1).rdmax.ToString();

        }
    }
}
