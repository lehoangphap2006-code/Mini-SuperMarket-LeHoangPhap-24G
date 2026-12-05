namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
        private Label lblKeyword;
        private TextBox txtId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private DataGridView dgvCustomers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            lblKeyword = new Label();
            txtId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 42, 120);
            lblTitle.Location = new Point(220, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(421, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // lblId
            // 
            lblId.Location = new Point(40, 65);
            lblId.Name = "lblId";
            lblId.Size = new Size(100, 23);
            lblId.TabIndex = 30;
            lblId.Text = "MA KHACH HANG ";
            // 
            // lblCustomerName
            // 
            lblCustomerName.Location = new Point(40, 105);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(100, 23);
            lblCustomerName.TabIndex = 29;
            lblCustomerName.Text = "TEN KHACH HANG ";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.Location = new Point(40, 145);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(100, 23);
            lblPhoneNumber.TabIndex = 28;
            lblPhoneNumber.Text = "SO DIEN THOAI";
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(40, 185);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(100, 23);
            lblAddress.TabIndex = 27;
            lblAddress.Text = "DIA CHI";
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.Location = new Point(40, 225);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(100, 23);
            lblRewardPoints.TabIndex = 26;
            lblRewardPoints.Text = "DIEM TICH LUY";
            // 
            // lblMembershipRank
            // 
            lblMembershipRank.Location = new Point(40, 265);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(100, 23);
            lblMembershipRank.TabIndex = 25;
            lblMembershipRank.Text = "HANG THANH VIEN";
            // 
            // lblKeyword
            // 
            lblKeyword.Location = new Point(40, 305);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(100, 23);
            lblKeyword.TabIndex = 24;
            lblKeyword.Text = "TIM KIEM";
            // 
            // txtId
            // 
            txtId.BackColor = Color.FromArgb(235, 239, 245);
            txtId.Location = new Point(531, 302);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(100, 27);
            txtId.TabIndex = 23;
            txtId.Text = "TIM KIEM";
            txtId.Click += btnSearch_Click;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(319, 369);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(100, 27);
            txtCustomerName.TabIndex = 22;
            txtCustomerName.Text = "CAP NHAT";
            txtCustomerName.Click += btnUpdate_Click;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(173, 369);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(100, 27);
            txtPhoneNumber.TabIndex = 21;
            txtPhoneNumber.Text = "THEM MOI";
            txtPhoneNumber.Click += btnAdd_Click;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(173, 185);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(458, 27);
            txtAddress.TabIndex = 31;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(40, 369);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(100, 27);
            txtRewardPoints.TabIndex = 19;
            txtRewardPoints.Text = "TAI DU LIEU";
            txtRewardPoints.Click += btnLoad_Click;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(469, 369);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(83, 27);
            txtKeyword.TabIndex = 18;
            txtKeyword.Text = "XOA";
            txtKeyword.Click += btnDelete_Click;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Thường", "Bạc", "Vàng", "Kim cương" });
            cboMembershipRank.Location = new Point(173, 265);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(275, 28);
            cboMembershipRank.TabIndex = 6;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(173, 65);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(154, 23);
            btnLoad.TabIndex = 17;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(173, 224);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(154, 23);
            btnAdd.TabIndex = 16;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(173, 184);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(458, 23);
            btnUpdate.TabIndex = 15;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(173, 145);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(458, 23);
            btnDelete.TabIndex = 14;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(173, 105);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(458, 23);
            btnSearch.TabIndex = 13;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(208, 225, 242);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(35, 45, 60);
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvCustomers.ColumnHeadersHeight = 34;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Window;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(30, 40, 55);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvCustomers.DefaultCellStyle = dataGridViewCellStyle12;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.Location = new Point(42, 430);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.RowTemplate.Height = 30;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(589, 145);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(173, 305);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(345, 27);
            textBox1.TabIndex = 32;
            // 
            // FormCustomerManagement
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(246, 248, 251);
            ClientSize = new Size(882, 600);
            Controls.Add(textBox1);
            Controls.Add(txtAddress);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtKeyword);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(txtId);
            Controls.Add(lblKeyword);
            Controls.Add(lblMembershipRank);
            Controls.Add(lblRewardPoints);
            Controls.Add(lblAddress);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblCustomerName);
            Controls.Add(lblId);
            Controls.Add(lblTitle);
            MinimumSize = new Size(820, 600);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigureLabel(Label label, string text, int x, int y)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10F);
            label.ForeColor = Color.FromArgb(45, 52, 62);
            label.Location = new Point(x, y + 3);
            label.Name = "lbl" + text.Replace(" ", string.Empty).Replace(":", string.Empty);
            label.Size = new Size(120, 19);
            label.TabIndex = 1;
            label.Text = text;
        }

        private static void ConfigureTextBox(TextBox textBox, string name, int x, int y, int width)
        {
            textBox.Font = new Font("Segoe UI", 10F);
            textBox.Location = new Point(x, y);
            textBox.Name = name;
            textBox.Size = new Size(width, 27);
            textBox.TabIndex = 2;
        }

        private static void ConfigureButton(Button button, string text, string name, int x, int y, int width)
        {
            button.BackColor = Color.FromArgb(226, 235, 246);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(165, 178, 194);
            button.Font = new Font("Segoe UI", 10F);
            button.Location = new Point(x, y);
            button.Name = name;
            button.Size = new Size(width, 40);
            button.TabIndex = 7;
            button.Text = text;
            button.UseVisualStyleBackColor = false;
        }

        #endregion

        private TextBox textBox1;
    }
}
