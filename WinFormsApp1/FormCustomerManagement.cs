using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();

            // Khởi tạo hạng thành viên nếu chưa có
            if (cboMembershipRank.Items.Count == 0)
            {
                cboMembershipRank.Items.AddRange(
                    new string[]
                    {
                        "Thường",
                        "Bạc",
                        "Vàng",
                        "Kim cương"
                    });
            }

            cboMembershipRank.SelectedIndex = 0;
        }

        // 1. Tự động tải dữ liệu khi mở Form
        private async void FormCustomerManagement_Load(
            object? sender, EventArgs e)
        {
            bool isAdmin =
                SessionManager.CurrentRole == "Admin";

            btnDelete.Enabled = isAdmin;

            btnDelete.Text = isAdmin
                ? "Xóa"
                : "Không có quyền";

            this.Text = "Quản lý khách hàng - Quyền: "
                + SessionManager.CurrentRole;

            await LoadDataAsync();
        }

        // 2. Lấy danh sách khách hàng
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var customers = await client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        "customers");

                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối: " + ex.Message);
            }
        }

        // 3. Nút tải dữ liệu
        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // 4. Chọn một dòng trong bảng
        private void dgvCustomers_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dgvCustomers.Rows[e.RowIndex].DataBoundItem
                is CustomerDto customer)
            {
                txtId.Text =
                    customer.CustomerId.ToString();

                txtCustomerName.Text =
                    customer.CustomerName;

                txtPhoneNumber.Text =
                    customer.PhoneNumber;

                txtAddress.Text =
                    customer.Address ?? "";

                txtRewardPoints.Text =
                    customer.RewardPoints.ToString();

                cboMembershipRank.SelectedItem =
                    customer.MembershipRank;
            }
        }

        // 5. Kiểm tra dữ liệu nhập
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(
                txtCustomerName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên khách hàng!");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                txtPhoneNumber.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập số điện thoại!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (!int.TryParse(
                txtRewardPoints.Text, out int points)
                || points < 0)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải là số nguyên không âm!");

                txtRewardPoints.Focus();
                return false;
            }

            if (cboMembershipRank.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn hạng thành viên!");

                return false;
            }

            return true;
        }

        // 6. Lấy dữ liệu từ các ô nhập
        private CustomerDto GetCustomerFromInputs(int id)
        {
            return new CustomerDto
            {
                CustomerId = id,

                CustomerName =
                    txtCustomerName.Text.Trim(),

                PhoneNumber =
                    txtPhoneNumber.Text.Trim(),

                Address =
                    txtAddress.Text.Trim(),

                RewardPoints =
                    int.Parse(txtRewardPoints.Text),

                MembershipRank =
                    cboMembershipRank.Text
            };
        }

        // 7. Nút thêm khách hàng
        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            var customer = GetCustomerFromInputs(0);

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .PostAsJsonAsync("customers", customer);

                // Kiểm tra trùng số điện thoại
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show(
                        "Số điện thoại đã tồn tại!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                response.EnsureSuccessStatusCode();

                MessageBox.Show(
                    "Thêm khách hàng thành công!");

                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm khách hàng: " + ex.Message);
            }
        }

        // 8. Nút cập nhật khách hàng
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!");

                return;
            }

            if (!ValidateInputs())
                return;

            var customer = GetCustomerFromInputs(id);

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .PutAsJsonAsync(
                        $"customers/{id}", customer);

                // Kiểm tra trùng số điện thoại
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show(
                        "Số điện thoại đã tồn tại!");

                    return;
                }

                response.EnsureSuccessStatusCode();

                MessageBox.Show(
                    "Cập nhật khách hàng thành công!");

                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật: " + ex.Message);
            }
        }

        // 9. Nút xóa khách hàng
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!");

                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa khách hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client
                    .DeleteAsync($"customers/{id}");

                response.EnsureSuccessStatusCode();

                MessageBox.Show(
                    "Xóa khách hàng thành công!");

                await LoadDataAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa: " + ex.Message);
            }
        }

        // 10. Nút tìm kiếm khách hàng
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
                var customers = await client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={Uri.EscapeDataString(keyword)}");

                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // 11. Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }

        // 12. Đối tượng nhận dữ liệu từ API
        public class CustomerDto
        {
            public int CustomerId { get; set; }

            public string CustomerName { get; set; }
                = string.Empty;

            public string PhoneNumber { get; set; }
                = string.Empty;

            public string? Address { get; set; }

            public int RewardPoints { get; set; }

            public string MembershipRank { get; set; }
                = "Thường";
        }
    }
}
