using Microsoft.VisualBasic;
using System.Windows.Forms;
using System.Timers;

namespace TurboSpam
{
    public partial class Form1 : Form
    {
        private bool Running = false;
        private bool cde = false;
        private bool tb1e = true;
        private bool fastmode = false;
        private int tb1v = 0;
        private string delayRecord = "0";
        private string tb1t = "";
        public int rdmax = 10;
        public int rdmin = 1;
        private int ClickSDINI = 0;
        private IDataObject lastClipboard = null;
        bool ignoreCheckEvent = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.Text = "500";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Running == false)
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("刷屏内容不能为空", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (radioButton1.Checked == true)
                {
                    Clipboard.SetText(textBox1.Text);
                }
                tb1e = trackBar1.Enabled;
                cde = textBox2.Enabled;
                button1.Text = "停止刷屏";
                Running = true;
                Form1.ActiveForm.WindowState = FormWindowState.Minimized;
                trackBar1.Enabled = false;
                textBox1.Enabled = false;
                textBox2.Enabled = false;
                checkBox1.Enabled = false;
                checkBox2.Enabled = false;
                radioButton1.Enabled = false;
                radioButton2.Enabled = false;
                Starting();
                return;
            }
            else if (Running == true)
            {
                Running = false;
                button1.Text = "开始刷屏";
                timer1.Stop();
                textBox1.Enabled = radioButton1.Checked;
                trackBar1.Enabled = tb1e;
                textBox2.Enabled = cde;
                checkBox1.Enabled = true;
                checkBox2.Enabled = true;
                radioButton1.Enabled = true;
                radioButton2.Enabled = true;
                if (lastClipboard != null) {
                    Clipboard.SetDataObject(lastClipboard);
                }
                return;

            }

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (trackBar1.Value == 0)
            {
                textBox2.Text = "500";
                return;
            }
            if (trackBar1.Value == 1)
            {
                textBox2.Text = "450";
                return;
            }
            if (trackBar1.Value == 2)
            {
                textBox2.Text = "400";
                return;
            }
            if (trackBar1.Value == 3)
            {
                textBox2.Text = "350";
                return;
            }
            if (trackBar1.Value == 4)
            {
                textBox2.Text = "300";
                return;
            }
            if (trackBar1.Value == 5)
            {
                textBox2.Text = "250";
                return;
            }
            if (trackBar1.Value == 6)
            {
                textBox2.Text = "200";
                return;
            }
            if (trackBar1.Value == 7)
            {
                textBox2.Text = "150";
                return;
            }
            if (trackBar1.Value == 8)
            {
                textBox2.Text = "100";
                return;
            }
            if (trackBar1.Value == 9)
            {
                textBox2.Text = "50";
                return;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                button1.Enabled = false;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;

            }

            else if (textBox2.Text == "0")
            {
                button1.Enabled = false;
                trackBar1.Value = 9;
                checkBox1.Checked = false;
                return;
            }
            else if (textBox2.Text.StartsWith("0"))
            {
                button1.Enabled = false;
                trackBar1.Value = 9;
                checkBox1.Checked = false;
                return;
            }

            else if (textBox2.Text == "1")
            {
                trackBar1.Enabled = false;
                tb1v = trackBar1.Value;
                trackBar1.Value = 9;
                checkBox1.Checked = true;
                button1.Enabled = true;
                return;
            }
            else if (textBox2.Text == "50")
            {
                trackBar1.Value = 9;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "100")
            {
                trackBar1.Value = 8;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "150")
            {
                trackBar1.Value = 7;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "200")
            {
                trackBar1.Value = 6;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "250")
            {
                trackBar1.Value = 5;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "300")
            {
                trackBar1.Value = 4;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "350")
            {
                trackBar1.Value = 3;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "400")
            {
                trackBar1.Value = 2;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "450")
            {
                trackBar1.Value = 1;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (textBox2.Text == "500")
            {
                trackBar1.Value = 0;
                trackBar1.Enabled = true;
                checkBox1.Checked = false;
                button1.Enabled = true;
                return;

            }
            else if (Convert.ToInt32(textBox2.Text) < 50)
            {
                trackBar1.Value = 9;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 100)
            {
                trackBar1.Value = 8;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 150)
            {
                trackBar1.Value = 7;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 200)
            {
                trackBar1.Value = 6;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 250)
            {
                trackBar1.Value = 5;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 300)
            {
                trackBar1.Value = 4;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 350)
            {
                trackBar1.Value = 3;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 400)
            {
                trackBar1.Value = 2;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 450)
            {
                trackBar1.Value = 1;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            else if (Convert.ToInt32(textBox2.Text) < 500)
            {
                trackBar1.Value = 0;
                button1.Enabled = true;
                trackBar1.Enabled = false;
                checkBox1.Checked = false;
                return;
            }
            button1.Enabled = true;
            trackBar1.Enabled = false;
            checkBox1.Checked = false;
        }

        private void checkBox1_Click(object sender, EventArgs e)
        {
            if (ignoreCheckEvent) return;
            if (checkBox1.Checked == true)
            {
                if (MessageBox.Show("极限模式将使用每次 1ms 延时(理论)速度进行刷屏操作\n使用此模式可能导致计算机出现无响应以及网络延时和大量流量使用", "WARNING", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    tb1v = trackBar1.Value;
                    delayRecord = textBox2.Text;
                    trackBar1.Value = 9;
                    textBox2.Text = "1";
                    return;
                }
                else
                {
                    checkBox1.Checked = false;
                    return;
                }
            }
            if (checkBox1.Checked == false)
            {
                trackBar1.Value = tb1v;
                textBox2.Text = delayRecord;
                return;
            }
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                textBox1.Enabled = true;
                textBox1.Text = tb1t;
                return;
            }
        }

        private void radioButton2_Click(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                tb1t = textBox1.Text;
                textBox1.Enabled = false;
                textBox1.Text = "[当前剪切板内容]";
                return;
            }
        }
        private void Starting()
        {
            lastClipboard = Clipboard.GetDataObject();
            if (checkBox2.Checked == true)
            {
                Random rnd = new Random();
                timer1.Interval = rnd.Next(rdmin, rdmax + 1);
                timer1.Start();
                return;
            }
            timer1.Interval = int.Parse(textBox2.Text);
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            SendKeys.Send("^v");
            SendKeys.Send("{ENTER}");
            if (checkBox1.Checked == false)
            {
                return;
            }

        }

        private void checkBox2_Click(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                fastmode = checkBox1.Checked;
                delayRecord = textBox2.Text;
                textBox2.Text = "0";
                tb1v = trackBar1.Value;
                tb1e = trackBar1.Enabled;
                trackBar1.Value = 9;
                trackBar1.Enabled = false;
                textBox2.Enabled = false;
                checkBox1.Enabled = false;
                Form2 f = new Form2();
                f.Owner = this;
                f.ShowDialog();
                return;
            }
            else if (checkBox2.Checked == false)
            {
                trackBar1.Enabled = tb1e;
                trackBar1.Value = tb1v;
                textBox2.Text = delayRecord;
                textBox2.Enabled = true;
                checkBox1.Enabled = true;
                return;
            }



        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (!textBox2.Enabled)
                return;
            bool isMainPlus = e.KeyCode == Keys.Oemplus && e.Shift;
            bool isMainMinus = e.KeyCode == Keys.OemMinus;
            bool isNumPadPlus = e.KeyCode == Keys.Add;
            bool isNumPadMinus = e.KeyCode == Keys.Subtract;

            if (!int.TryParse(textBox2.Text, out int value))
                return;

            if (isMainPlus || isNumPadPlus)
            {
                e.SuppressKeyPress = true;
                value += 50;

                if (value > 1000)
                    value = 1000;
            }

            if (isMainMinus || isNumPadMinus)
            {
                e.SuppressKeyPress = true;
                value -= 50;

                if (value < 0)
                    value = 0;
            }

            textBox2.Text = value.ToString();
            textBox2.SelectionStart = textBox2.Text.Length;
        }

        private void trackBar1_KeyDown(object sender, KeyEventArgs e)
        {

            if (!trackBar1.Enabled)
                return;

            bool isMainPlus = e.KeyCode == Keys.Oemplus && e.Shift;
            bool isMainMinus = e.KeyCode == Keys.OemMinus;
            bool isNumPadPlus = e.KeyCode == Keys.Add;
            bool isNumPadMinus = e.KeyCode == Keys.Subtract;
            bool changed = false;

            if (isMainPlus || isNumPadPlus)
            {
                e.SuppressKeyPress = true;
                if (trackBar1.Value < trackBar1.Maximum)
                {
                    trackBar1.Value++;
                    changed = true;
                }
            }

            if (isMainMinus || isNumPadMinus)
            {
                e.SuppressKeyPress = true;
                if (trackBar1.Value > trackBar1.Minimum)
                {
                    trackBar1.Value--;
                    changed = true;
                }
            }

            if (changed)
            {
                trackBar1_Scroll(trackBar1, EventArgs.Empty);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ClickSDINI = ClickSDINI + 1;
            if (ClickSDINI == 2)
            {
                MessageBox.Show("点我干嘛？", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (ClickSDINI == 4)
            {
                MessageBox.Show("这里什么也没有", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (ClickSDINI == 8)
            {
                MessageBox.Show("没碗没料了是吧", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MessageBox.Show("再点一次即可启动毁灭模式", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                label6.Text = "毁灭模式";
                label6.ForeColor = Color.Red;
                return;
            }
            else if (ClickSDINI == 9)
            {;
                MessageBox.Show("正在从 SDINI-HOST 下载 野生360危险卫士", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MessageBox.Show("假的，但下次可能就是真的了", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                label6.Text = "By SDINI";
                label6.ForeColor = Color.Black;
                return;
            }
            else if (ClickSDINI == 10)
            {
                label6.Text = "By SDINI";
                label6.ForeColor = Color.Red;
                return;
            }
            else if (ClickSDINI == 11)
            {
                MessageBox.Show("刑，让你点，我把这标签去掉总可以了吧", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                label6.ForeColor= Color.Black;
                return;
            }
            else if (ClickSDINI == 12)
            {
                label6.Text = "        ";
                return;
            }
            else if (ClickSDINI == 17)
            {
                MessageBox.Show("你就那么想知道这里有什么吗，这里真的什么也没有", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (ClickSDINI == 22)
            {
                MessageBox.Show("不要再点了，这里真的什么也没有", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (ClickSDINI == 26)
            {
                MessageBox.Show("我最后再说一次，这里真的什么也没有，不要继续点了！", "SDINI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }
    }
}
