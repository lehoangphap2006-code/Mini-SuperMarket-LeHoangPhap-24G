namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            //
            // lblUser
            //
            lblUser.AutoSize = true;
            lblUser.Location = new Point(43, 42);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(78, 20);
            lblUser.TabIndex = 0;
            lblUser.Text = "Tài khoản:";
            //
            // lblPass
            //
            lblPass.AutoSize = true;
            lblPass.Location = new Point(43, 94);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(72, 20);
            lblPass.TabIndex = 1;
            lblPass.Text = "Mật khẩu:";
            //
            // txtUser
            //
            txtUser.Location = new Point(145, 39);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(240, 27);
            txtUser.TabIndex = 2;
            //
            // txtPass
            //
            txtPass.Location = new Point(145, 91);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(240, 27);
            txtPass.TabIndex = 3;
            txtPass.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(145, 145);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(240, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            //
            // FormLogin
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 225);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(lblUser);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
