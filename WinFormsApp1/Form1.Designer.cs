namespace MiniSupermarket.WinForms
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
            btnLogout = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(150, 100);
            button1.Name = "button1";
            button1.Size = new Size(380, 70);
            button1.TabIndex = 0;
            button1.Text = "Quản lý nhóm hàng";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnCategory_Click;
            // 
            // button2
            // 
            button2.Location = new Point(150, 190);
            button2.Name = "button2";
            button2.Size = new Size(380, 70);
            button2.TabIndex = 1;
            button2.Text = "Quản lý khách hàng";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnCustomer_Click;
            // 
            // button3
            // 
            button3.Location = new Point(150, 281);
            button3.Name = "button3";
            button3.Size = new Size(380, 70);
            button3.TabIndex = 2;
            button3.Text = "Thoát chương trình";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnExit_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(150, 370);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(380, 50);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(242, 39);
            label1.Name = "label1";
            label1.Size = new Size(166, 20);
            label1.TabIndex = 3;
            label1.Text = "QUẢN LÝ SIÊU THỊ MINI";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 450);
            Controls.Add(label1);
            Controls.Add(btnLogout);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Zen Mart | Quản lý cửa hàng bán lẻ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button btnLogout;
        private Label label1;
    }
}
