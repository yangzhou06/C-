namespace SystemReactive基础
{ 
    partial class 转换NET事件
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary> 
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label1 = new Label();
            button7 = new Button();
            label2 = new Label();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "示例一";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 54);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "示例二";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(12, 94);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "示例三";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(12, 134);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 3;
            button4.Text = "示例四";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(12, 173);
            button5.Name = "button5";
            button5.Size = new Size(122, 23);
            button5.TabIndex = 4;
            button5.Text = "向上下文发送通知";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(12, 212);
            button6.Name = "button6";
            button6.Size = new Size(122, 23);
            button6.TabIndex = 5;
            button6.Text = "更新UI线程";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Button6_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 215);
            label1.Name = "label1";
            label1.Size = new Size(43, 17);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // button7
            // 
            button7.Location = new Point(12, 256);
            button7.Name = "button7";
            button7.Size = new Size(122, 23);
            button7.TabIndex = 7;
            button7.Text = " 离开UI线程";
            button7.UseVisualStyleBackColor = true;
            button7.Click += Button7_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(147, 262);
            label2.Name = "label2";
            label2.Size = new Size(43, 17);
            label2.TabIndex = 8;
            label2.Text = "label2";
            // 
            // button8
            // 
            button8.Location = new Point(12, 303);
            button8.Name = "button8";
            button8.Size = new Size(208, 23);
            button8.TabIndex = 9;
            button8.Text = "使用窗口和缓冲来分组事件数据";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(12, 341);
            button9.Name = "button9";
            button9.Size = new Size(208, 23);
            button9.TabIndex = 10;
            button9.Text = "使用窗口和缓冲来分组事件数据1";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Button9_Click;
            // 
            // button10
            // 
            button10.Location = new Point(12, 385);
            button10.Name = "button10";
            button10.Size = new Size(208, 23);
            button10.TabIndex = 11;
            button10.Text = "用于时间跨度";
            button10.UseVisualStyleBackColor = true;
            button10.Click += Button10_Click;
            // 
            // button11
            // 
            button11.Location = new Point(284, 12);
            button11.Name = "button11";
            button11.Size = new Size(208, 23);
            button11.TabIndex = 12;
            button11.Text = "通过节流和采样控制事件流";
            button11.UseVisualStyleBackColor = true;
            button11.Click += Button11_Click;
            // 
            // button12
            // 
            button12.Location = new Point(284, 54);
            button12.Name = "button12";
            button12.Size = new Size(208, 23);
            button12.TabIndex = 13;
            button12.Text = "通过节流和采样控制事件流1";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Location = new Point(284, 105);
            button13.Name = "button13";
            button13.Size = new Size(208, 23);
            button13.TabIndex = 14;
            button13.Text = "超时";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // button14
            // 
            button14.Location = new Point(284, 148);
            button14.Name = "button14";
            button14.Size = new Size(208, 23);
            button14.TabIndex = 15;
            button14.Text = "超时1";
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // button15
            // 
            button15.Location = new Point(284, 191);
            button15.Name = "button15";
            button15.Size = new Size(208, 23);
            button15.TabIndex = 16;
            button15.Text = "由监听鼠标转移到监听鼠标点击";
            button15.UseVisualStyleBackColor = true;
            button15.Click += button15_Click;
            // 
            // 转换NET事件
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(label2);
            Controls.Add(button7);
            Controls.Add(label1);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "转换NET事件";
            Text = "转换NET事件";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label1;
        private Button button7;
        private Label label2;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
    }
}