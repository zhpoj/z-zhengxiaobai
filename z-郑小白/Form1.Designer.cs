namespace z_郑小白
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label1 = new Label();
            label2 = new Label();
            dot_runup = new Button();
            dot_rundown = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(124, 150);
            button1.Name = "button1";
            button1.Size = new Size(119, 53);
            button1.TabIndex = 0;
            button1.Text = "打开";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(295, 156);
            button2.Name = "button2";
            button2.Size = new Size(108, 36);
            button2.TabIndex = 1;
            button2.Text = "1轴正转";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(456, 156);
            button3.Name = "button3";
            button3.Size = new Size(105, 36);
            button3.TabIndex = 2;
            button3.Text = "1轴反转";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(606, 160);
            button4.Name = "button4";
            button4.Size = new Size(94, 32);
            button4.TabIndex = 3;
            button4.Text = "1轴停止";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 244);
            label1.Name = "label1";
            label1.Size = new Size(39, 24);
            label1.TabIndex = 4;
            label1.Text = "1轴";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Red;
            label2.Location = new Point(112, 244);
            label2.Name = "label2";
            label2.Size = new Size(25, 24);
            label2.TabIndex = 5;
            label2.Text = "   ";
            // 
            // dot_runup
            // 
            dot_runup.Location = new Point(295, 240);
            dot_runup.Name = "dot_runup";
            dot_runup.Size = new Size(95, 32);
            dot_runup.TabIndex = 6;
            dot_runup.Text = "一轴点正";
            dot_runup.UseVisualStyleBackColor = true;
            dot_runup.Click += dot_runup_Click;
            dot_runup.MouseDown += dot_runup_MouseDown;
            dot_runup.MouseUp += dot_runup_MouseUp;
            // 
            // dot_rundown
            // 
            dot_rundown.Location = new Point(456, 238);
            dot_rundown.Name = "dot_rundown";
            dot_rundown.Size = new Size(94, 34);
            dot_rundown.TabIndex = 7;
            dot_rundown.Text = "一轴点反";
            dot_rundown.UseVisualStyleBackColor = true;
            dot_rundown.MouseDown += dot_rundown_MouseDown;
            dot_rundown.MouseUp += dot_rundown_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dot_rundown);
            Controls.Add(dot_runup);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label1;
        private Label label2;
        private Button dot_runup;
        private Button dot_rundown;
    }
}
