namespace z_郑小白
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            dot_rundown.Enabled = false;
            dot_runup.Enabled = false;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (WJ_API.WJ_Open(0) == 0)
            {
                MessageBox.Show("连接成功");
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                dot_rundown.Enabled = true;
                dot_runup.Enabled = true;
            }
            else
            {
                MessageBox.Show("连接失败");
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                dot_rundown.Enabled = true;
                dot_runup.Enabled = true;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            WJ_API.WJ_Move_Axis_Vel(1, -10);
            label2.BackColor = Color.Green;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            WJ_API.WJ_Move_Axis_Vel(1, 10);
            label2.BackColor = Color.Green;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            WJ_API.WJ_Move_Axis_Emergency_Stop(1);
            label2.BackColor = Color.Red;
        }

        private void dot_runup_Click(object sender, EventArgs e)
        {

        }

        private void dot_runup_MouseDown(object sender, MouseEventArgs e)
        {
            WJ_API.WJ_Move_Axis_Vel(1, 10);
            label2.BackColor = Color.Green;

        }

        private void dot_runup_MouseUp(object sender, MouseEventArgs e)
        {
            WJ_API.WJ_Move_Axis_Emergency_Stop(1);
            label2.BackColor = Color.Red;

        }

        private void dot_rundown_MouseDown(object sender, MouseEventArgs e)
        {
            WJ_API.WJ_Move_Axis_Vel(1, -10);
            label2.BackColor = Color.Green;
        }

        private void dot_rundown_MouseUp(object sender, MouseEventArgs e)
        {
            WJ_API.WJ_Move_Axis_Emergency_Stop(1);
            label2.BackColor = Color.Red;
        }
    }
}
