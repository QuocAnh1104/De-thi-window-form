namespace DeThi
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
            components = new System.ComponentModel.Container();
            button_lamBai = new Button();
            groupBox_q1 = new GroupBox();
            radio_Q1_khong = new RadioButton();
            radio_Q1_co = new RadioButton();
            label_Q1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            label_countDown = new Label();
            button_nopBai = new Button();
            button_next = new Button();
            groupBox_q1.SuspendLayout();
            SuspendLayout();
            // 
            // button_lamBai
            // 
            button_lamBai.Location = new Point(615, 169);
            button_lamBai.Name = "button_lamBai";
            button_lamBai.Size = new Size(112, 34);
            button_lamBai.TabIndex = 0;
            button_lamBai.Text = "Lam bai";
            button_lamBai.UseVisualStyleBackColor = true;
            button_lamBai.Click += button_lamBai_Click;
            // 
            // groupBox_q1
            // 
            groupBox_q1.Controls.Add(radio_Q1_khong);
            groupBox_q1.Controls.Add(radio_Q1_co);
            groupBox_q1.Controls.Add(label_Q1);
            groupBox_q1.Location = new Point(50, 134);
            groupBox_q1.Name = "groupBox_q1";
            groupBox_q1.Size = new Size(396, 226);
            groupBox_q1.TabIndex = 1;
            groupBox_q1.TabStop = false;
            groupBox_q1.Text = "Cau hoi 1";
            // 
            // radio_Q1_khong
            // 
            radio_Q1_khong.AutoCheck = false;
            radio_Q1_khong.AutoSize = true;
            radio_Q1_khong.Location = new Point(21, 150);
            radio_Q1_khong.Name = "radio_Q1_khong";
            radio_Q1_khong.Size = new Size(89, 29);
            radio_Q1_khong.TabIndex = 4;
            radio_Q1_khong.TabStop = true;
            radio_Q1_khong.Text = "Khong";
            radio_Q1_khong.UseVisualStyleBackColor = true;
            radio_Q1_khong.Click += radio_Q1_khong_Click;
            // 
            // radio_Q1_co
            // 
            radio_Q1_co.AutoCheck = false;
            radio_Q1_co.AutoSize = true;
            radio_Q1_co.Location = new Point(23, 98);
            radio_Q1_co.Name = "radio_Q1_co";
            radio_Q1_co.Size = new Size(59, 29);
            radio_Q1_co.TabIndex = 3;
            radio_Q1_co.TabStop = true;
            radio_Q1_co.Text = "Co";
            radio_Q1_co.UseVisualStyleBackColor = true;
            radio_Q1_co.Click += radio_Q1_co_Click;
            // 
            // label_Q1
            // 
            label_Q1.AutoSize = true;
            label_Q1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label_Q1.Location = new Point(16, 40);
            label_Q1.Name = "label_Q1";
            label_Q1.Size = new Size(183, 25);
            label_Q1.TabIndex = 2;
            label_Q1.Text = "Thich di hoc khong?";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // label_countDown
            // 
            label_countDown.AutoSize = true;
            label_countDown.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label_countDown.Location = new Point(521, 41);
            label_countDown.Name = "label_countDown";
            label_countDown.Size = new Size(47, 25);
            label_countDown.TabIndex = 2;
            label_countDown.Text = "5:00";
            // 
            // button_nopBai
            // 
            button_nopBai.Location = new Point(615, 284);
            button_nopBai.Name = "button_nopBai";
            button_nopBai.Size = new Size(112, 34);
            button_nopBai.TabIndex = 3;
            button_nopBai.Text = "Nop bai";
            button_nopBai.UseVisualStyleBackColor = true;
            button_nopBai.Click += button_nopBai_Click;
            // 
            // button_next
            // 
            button_next.Location = new Point(615, 227);
            button_next.Name = "button_next";
            button_next.Size = new Size(112, 34);
            button_next.TabIndex = 4;
            button_next.Text = "Q next";
            button_next.UseVisualStyleBackColor = true;
            button_next.Click += button_next_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 595);
            Controls.Add(button_next);
            Controls.Add(button_nopBai);
            Controls.Add(label_countDown);
            Controls.Add(groupBox_q1);
            Controls.Add(button_lamBai);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox_q1.ResumeLayout(false);
            groupBox_q1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_lamBai;
        private GroupBox groupBox_q1;
        private Label label_Q1;
        private RadioButton radio_Q1_khong;
        private RadioButton radio_Q1_co;
        private System.Windows.Forms.Timer timer1;
        private Label label_countDown;
        private Button button_nopBai;
        private Button button_next;
    }
}
