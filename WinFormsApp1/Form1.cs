using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCategory_Click(
            object? sender, EventArgs e)
        {
            using var form = new FromCategoryManagement();
            form.ShowDialog(this);
        }

        private void btnCustomer_Click(
            object? sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog(this);
        }

        private void btnExit_Click(
            object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(
            object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            SessionManager.ClearSession();
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
