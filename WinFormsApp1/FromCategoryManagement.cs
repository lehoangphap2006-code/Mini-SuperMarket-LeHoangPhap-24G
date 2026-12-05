
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FromCategoryManagement : Form
    {
        public FromCategoryManagement()
        {
            InitializeComponent();
        }

        // Tai du lieu khi mo Form
        private async void FormCategoryManagement_Load(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Lay danh sach nhom hang
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                dgvCategories.DataSource = await client
                    .GetFromJsonAsync<List<CategoryDto>>("categories");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // Nut tai du lieu
        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Chon dong du lieu
        private void dgvCategories_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dgvCategories.Rows[e.RowIndex].DataBoundItem
                is CategoryDto category)
            {
                txtId.Text = category.CategoryId.ToString();
                txtCategoryName.Text = category.CategoryName;
                txtDescription.Text = category.Description ?? "";
            }
        }

        // Them moi
        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!");
                return;
            }

            var category = new CategoryDto
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .PostAsJsonAsync("categories", category);

                response.EnsureSuccessStatusCode();

                MessageBox.Show("Thêm thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // Cap nhat
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Tên không được trống!");
                return;
            }

            var category = new CategoryDto
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .PutAsJsonAsync($"categories/{id}", category);

                response.EnsureSuccessStatusCode();

                MessageBox.Show("Cập nhật thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        // Xoa nhom hang
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .DeleteAsync($"categories/{id}");

                response.EnsureSuccessStatusCode();

                MessageBox.Show("Xóa thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // Tim kiem
        private async void btnSearch_Click(
            object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                dgvCategories.DataSource = await client
                    .GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={Uri.EscapeDataString(keyword)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Xoa trang cac o nhap
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        // Doi tuong nhan du lieu tu API
        public class CategoryDto
        {
            public int CategoryId { get; set; }

            public string CategoryName { get; set; }
                = string.Empty;

            public string? Description { get; set; }
        }

        private void dgvCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
