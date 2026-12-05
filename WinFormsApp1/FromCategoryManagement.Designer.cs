namespace MiniSupermarket.WinForms
{
    partial class FromCategoryManagement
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
            lblTitle = new Label();
            lblld = new Label();
            lblName = new Label();
            label4 = new Label();
            label5 = new Label();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            bntDelete = new Button();
            btnSearch = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(263, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(429, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý nhóm hàng hóa ";
            // 
            // lblld
            // 
            lblld.AutoSize = true;
            lblld.Font = new Font("Segoe UI", 12F);
            lblld.ForeColor = Color.Black;
            lblld.Location = new Point(46, 113);
            lblld.Name = "lblld";
            lblld.Size = new Size(148, 28);
            lblld.TabIndex = 1;
            lblld.Text = "mã nhóm hàng:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(46, 180);
            lblName.Name = "lblName";
            lblName.Size = new Size(149, 28);
            lblName.TabIndex = 2;
            lblName.Text = "tên nhóm hàng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(46, 247);
            label4.Name = "label4";
            label4.Size = new Size(67, 28);
            label4.TabIndex = 3;
            label4.Text = "mô tả:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(46, 313);
            label5.Name = "label5";
            label5.Size = new Size(92, 28);
            label5.TabIndex = 4;
            label5.Text = "tìm kiếm:";
            // 
            // txtId
            // 
            txtId.Location = new Point(189, 116);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.Size = new Size(637, 27);
            txtId.TabIndex = 5;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(189, 183);
            txtCategoryName.Margin = new Padding(3, 4, 3, 4);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(637, 27);
            txtCategoryName.TabIndex = 6;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(189, 248);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(637, 27);
            txtDescription.TabIndex = 7;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(189, 317);
            txtKeyword.Margin = new Padding(3, 4, 3, 4);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(544, 27);
            txtKeyword.TabIndex = 8;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(219, 387);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(93, 41);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Tải dữ liệu ";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(386, 387);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(88, 41);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "thêm mới ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(543, 387);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 41);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // bntDelete
            // 
            bntDelete.Location = new Point(690, 387);
            bntDelete.Margin = new Padding(3, 4, 3, 4);
            bntDelete.Name = "bntDelete";
            bntDelete.Size = new Size(90, 41);
            bntDelete.TabIndex = 12;
            bntDelete.Text = "xóa";
            bntDelete.UseVisualStyleBackColor = true;
            bntDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(741, 317);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(86, 31);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "tìm kiếm ";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(46, 450);
            dgvCategories.Margin = new Padding(3, 4, 3, 4);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(781, 307);
            dgvCategories.TabIndex = 14;
            dgvCategories.CellClick += dgvCategories_CellClick;
            dgvCategories.CellContentClick += dgvCategories_CellContentClick;
            // 
            // FromCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 825);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(bntDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblName);
            Controls.Add(lblld);
            Controls.Add(lblTitle);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FromCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "quản lý nhóm hàng hóa ";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblld;
        private Label lblName;
        private Label label4;
        private Label label5;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button bntDelete;
        private Button btnSearch;
        private DataGridView dgvCategories;
    }
}