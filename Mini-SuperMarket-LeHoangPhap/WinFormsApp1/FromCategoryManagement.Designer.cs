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
            txtld = new TextBox();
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
            lblTitle.Location = new Point(230, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(347, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý nhóm hàng hóa ";
            lblTitle.Click += label1_Click;
            // 
            // lblld
            // 
            lblld.AutoSize = true;
            lblld.Font = new Font("Segoe UI", 12F);
            lblld.ForeColor = Color.Black;
            lblld.Location = new Point(40, 85);
            lblld.Name = "lblld";
            lblld.Size = new Size(119, 21);
            lblld.TabIndex = 1;
            lblld.Text = "mã nhóm hàng:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(40, 135);
            lblName.Name = "lblName";
            lblName.Size = new Size(119, 21);
            lblName.TabIndex = 2;
            lblName.Text = "tên nhóm hàng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(40, 185);
            label4.Name = "label4";
            label4.Size = new Size(53, 21);
            label4.TabIndex = 3;
            label4.Text = "mô tả:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(40, 235);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 4;
            label5.Text = "tìm kiếm:";
            // 
            // txtld
            // 
            txtld.Location = new Point(165, 87);
            txtld.Name = "txtld";
            txtld.ReadOnly = true;
            txtld.Size = new Size(558, 23);
            txtld.TabIndex = 5;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(165, 137);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.ReadOnly = true;
            txtCategoryName.Size = new Size(558, 23);
            txtCategoryName.TabIndex = 6;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(124, 186);
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(599, 23);
            txtDescription.TabIndex = 7;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(125, 238);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.ReadOnly = true;
            txtKeyword.Size = new Size(517, 23);
            txtKeyword.TabIndex = 8;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(192, 290);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(81, 31);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Tải dữ liệu ";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(338, 290);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(77, 31);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "thêm mới ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button2_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(475, 290);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(79, 31);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // bntDelete
            // 
            bntDelete.Location = new Point(604, 290);
            bntDelete.Name = "bntDelete";
            bntDelete.Size = new Size(79, 31);
            bntDelete.TabIndex = 12;
            bntDelete.Text = "xóa";
            bntDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(648, 238);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "tìm kiếm ";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(40, 350);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(790, 230);
            dgvCategories.TabIndex = 14;
            // 
            // FromCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 619);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(bntDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtld);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblName);
            Controls.Add(lblld);
            Controls.Add(lblTitle);
            Name = "FromCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "quản lý nhóm hàng hóa ";
            Load += FromCategoryManagement_Load;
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
        private TextBox txtld;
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