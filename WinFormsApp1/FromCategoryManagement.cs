using System;
using System.Collections.Generic;
using System.Net;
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

        // Tạo HttpClient có đính kèm JWT Token
        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        // Tải dữ liệu khi mở Form
        private async void FromCategoryManagement_Load(
            object? sender, EventArgs e)
        {
            bool isAdmin = SessionManager.CurrentRole == "Admin";
            bool isCashier = SessionManager.CurrentRole == "Cashier";
            bool isAuthorized = isAdmin || isCashier;

            // Admin và Cashier đều được tải dữ liệu và tìm kiếm
            btnLoad.Enabled = isAuthorized;
            btnSearch.Enabled = isAuthorized;

            // Chỉ Admin được thêm, cập nhật hoặc xóa nhóm hàng
            btnAdd.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            // Nội dung nút
            btnUpdate.Text = "Cập nhật";
            btnDelete.Text = "Xóa";

            txtId.ReadOnly = true;

            this.Text = "Quản lý nhóm hàng hóa - Quyền: "
                + SessionManager.CurrentRole;

            if (isAuthorized)
            {
                await LoadDataAsync();
            }
        }

        // Lấy danh sách nhóm hàng
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var categories = await client
                    .GetFromJsonAsync<List<CategoryDto>>(
                        "categories");

                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi quyền truy cập hoặc mất kết nối: "
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút tải dữ liệu
        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Chọn dòng dữ liệu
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

        // Kiểm tra dữ liệu nhóm hàng
        private bool ValidateInputs()
        {
            string name = txtCategoryName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!");
                txtCategoryName.Focus();
                return false;
            }

            if (name.Length > 100)
            {
                MessageBox.Show("Tên nhóm hàng không vượt quá 100 ký tự!");
                txtCategoryName.Focus();
                return false;
            }

            if (txtDescription.Text.Trim().Length > 255)
            {
                MessageBox.Show("Mô tả không vượt quá 255 ký tự!");
                txtDescription.Focus();
                return false;
            }

            return true;
        }

        // Thêm mới nhóm hàng
        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền thêm nhóm hàng!",
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs())
                return;

            var category = new CategoryDto
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                using var response = await client
                    .PostAsJsonAsync("categories", category);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể thêm nhóm hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Thêm thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // Cập nhật nhóm hàng
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra quyền cập nhật
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền cập nhật nhóm hàng!",
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra mã nhóm hàng
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");
                return;
            }

            if (!ValidateInputs())
                return;

            var category = new CategoryDto
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .PutAsJsonAsync($"categories/{id}", category);

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền cập nhật nhóm hàng!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể cập nhật nhóm hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật thành công!");

                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        // Xóa nhóm hàng
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra quyền xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa nhóm hàng!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa nhóm hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .DeleteAsync($"categories/{id}");

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền xóa nhóm hàng!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể xóa nhóm hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xóa thành công!");

                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // Tìm kiếm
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
                using var client = GetAuthenticatedClient();
                dgvCategories.DataSource = await client
                    .GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={Uri.EscapeDataString(keyword)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Xóa trắng các ô nhập
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        // Đối tượng nhận dữ liệu từ API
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
