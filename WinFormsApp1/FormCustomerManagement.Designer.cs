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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            lblId.Size = new Size(127, 23);
            lblId.TabIndex = 30;
            lblId.Text = "mã khách hàng  ";
            // 
            // lblCustomerName
            // 
            lblCustomerName.Location = new Point(40, 105);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(127, 23);
            lblCustomerName.TabIndex = 29;
            lblCustomerName.Text = "tên khách hàng";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.Location = new Point(40, 145);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(127, 23);
            lblPhoneNumber.TabIndex = 28;
            lblPhoneNumber.Text = "số điện thoại ";
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(40, 185);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(127, 23);
            lblAddress.TabIndex = 27;
            lblAddress.Text = "địa chỉ";
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.Location = new Point(40, 225);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(127, 23);
            lblRewardPoints.TabIndex = 26;
            lblRewardPoints.Text = "điểm tích lũy ";
            // 
            // lblMembershipRank
            // 
            lblMembershipRank.Location = new Point(40, 265);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(127, 23);
            lblMembershipRank.TabIndex = 25;
            lblMembershipRank.Text = "hàng thành viên ";
            // 
            // lblKeyword
            // 
            lblKeyword.Location = new Point(40, 305);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(127, 23);
            lblKeyword.TabIndex = 24;
            lblKeyword.Text = "TIM KIEM";
            // 
            // txtId
            // 
            txtId.BackColor = Color.FromArgb(235, 239, 245);
            txtId.Location = new Point(173, 62);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(458, 27);
            txtId.TabIndex = 5;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(173, 102);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(458, 27);
            txtCustomerName.TabIndex = 6;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(173, 142);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(458, 27);
            txtPhoneNumber.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(173, 182);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(458, 27);
            txtAddress.TabIndex = 8;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(173, 222);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(458, 27);
            txtRewardPoints.TabIndex = 9;
            txtRewardPoints.Text = "0";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(173, 302);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(458, 27);
            txtKeyword.TabIndex = 11;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Thường", "Bạc", "Vàng", "Kim cương" });
            cboMembershipRank.Location = new Point(173, 262);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(275, 28);
            cboMembershipRank.TabIndex = 10;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(40, 355);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 36);
            btnLoad.TabIndex = 12;
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(159, 355);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 36);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(278, 355);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 36);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(397, 355);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 36);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(516, 355);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(115, 36);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(208, 225, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(35, 45, 60);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCustomers.ColumnHeadersHeight = 34;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 40, 55);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCustomers.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.Location = new Point(42, 410);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.RowTemplate.Height = 30;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(798, 165);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // FormCustomerManagement
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(246, 248, 251);
            ClientSize = new Size(882, 600);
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

            }
        }
