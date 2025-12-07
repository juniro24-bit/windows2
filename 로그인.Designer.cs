namespace _9장장
{
    partial class 로그인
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
            button6 = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label12 = new Label();
            label11 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // button6
            // 
            button6.Location = new Point(156, 144);
            button6.Name = "button6";
            button6.Size = new Size(55, 23);
            button6.TabIndex = 3;
            button6.Text = "로그인";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(156, 98);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(143, 23);
            textBox2.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(156, 66);
            textBox1.MaxLength = 20;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(143, 23);
            textBox1.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(83, 101);
            label12.Name = "label12";
            label12.Size = new Size(55, 15);
            label12.TabIndex = 15;
            label12.Text = "비밀번호";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(95, 69);
            label11.Name = "label11";
            label11.Size = new Size(43, 15);
            label11.TabIndex = 14;
            label11.Text = "아이디";
            // 
            // button1
            // 
            button1.Location = new Point(235, 144);
            button1.Name = "button1";
            button1.Size = new Size(64, 23);
            button1.TabIndex = 4;
            button1.Text = "회원가입";
            button1.UseVisualStyleBackColor = true;
            // 
            // 로그인
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 320);
            Controls.Add(button1);
            Controls.Add(button6);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label12);
            Controls.Add(label11);
            Name = "로그인";
            Text = "로그인";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Button button6;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label12;
        private Label label11;
        private Button button1;
    }
}