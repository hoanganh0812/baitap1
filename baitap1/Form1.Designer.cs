namespace baitap1
{
    partial class FrmBai1_1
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
            txtUser = new Label();
            textBox1 = new TextBox();
            txtPass = new Label();
            textBox2 = new TextBox();
            btnDangnhap = new Button();
            button2 = new Button();
            button3 = new Button();
            chkNho = new CheckBox();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.AutoSize = true;
            txtUser.Location = new Point(96, 73);
            txtUser.Margin = new Padding(4, 0, 4, 0);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(105, 19);
            txtUser.TabIndex = 0;
            txtUser.Text = "Tên đăng nhập";
            txtUser.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(213, 70);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(327, 27);
            textBox1.TabIndex = 1;
            // 
            // txtPass
            // 
            txtPass.AutoSize = true;
            txtPass.Location = new Point(96, 118);
            txtPass.Margin = new Padding(4, 0, 4, 0);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(71, 19);
            txtPass.TabIndex = 2;
            txtPass.Text = "Mật khẩu";
            txtPass.Click += label2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(213, 118);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(327, 27);
            textBox2.TabIndex = 3;
            // 
            // btnDangnhap
            // 
            btnDangnhap.Location = new Point(131, 288);
            btnDangnhap.Margin = new Padding(4);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(96, 29);
            btnDangnhap.TabIndex = 6;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = true;
            btnDangnhap.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(275, 288);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(107, 29);
            button2.TabIndex = 7;
            button2.Text = "Xoá";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(428, 288);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(91, 29);
            button3.TabIndex = 8;
            button3.Text = "Dừng";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // chkNho
            // 
            chkNho.AutoSize = true;
            chkNho.Location = new Point(96, 188);
            chkNho.Name = "chkNho";
            chkNho.Size = new Size(86, 23);
            chkNho.TabIndex = 9;
            chkNho.Text = "Ghi Nhớ";
            chkNho.UseVisualStyleBackColor = true;
            chkNho.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // FrmBai1_1
            // 
            AcceptButton = btnDangnhap;
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            CancelButton = button3;
            ClientSize = new Size(603, 461);
            Controls.Add(chkNho);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnDangnhap);
            Controls.Add(textBox2);
            Controls.Add(txtPass);
            Controls.Add(textBox1);
            Controls.Add(txtUser);
            Font = new Font("Times New Roman", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmBai1_1";
            Text = "Form Đăng Nhập";
            Load += chkNho_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtUser;
        private TextBox textBox1;
        private Label txtPass;
        private TextBox textBox2;
        private Button btnDangnhap;
        private Button button2;
        private Button button3;
        private CheckBox chkNho;
    }
}
