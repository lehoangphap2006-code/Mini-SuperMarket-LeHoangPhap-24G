using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Khởi tạo hạng thành viên theo chuẩn CSDL (Chuẩn, Bạc, Vàng, Kim cương)
            if (cboMembershipRank.Items.Count == 0)
            {
                cboMembershipRank.Items.AddRange(
                    new string[]
                    {
                        "Chuẩn",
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
            bool isAdmin = SessionManager.CurrentRole == "Admin";
            bool isCashier = SessionManager.CurrentRole == "Cashier";
            bool isAuthorized = isAdmin || isCashier;

            // Admin và Cashier đều được sử dụng
            btnLoad.Enabled = isAuthorized;
            btnAdd.Enabled = isAuthorized;
            btnSearch.Enabled = isAuthorized;

            // Cashier vẫn bấm được nút cập nhật (Backend kiểm soát quyền Admin)
            btnUpdate.Enabled = isAuthorized;

            // Chỉ Admin được bấm nút xóa
            btnDelete.Enabled = isAdmin;

            // Nội dung nút
            btnUpdate.Text = "Cập nhật";
            btnDelete.Text = "Xóa";

            txtId.ReadOnly = true;

            this.Text = "Quản lý khách hàng - Quyền: "
                + SessionManager.CurrentRole;

            if (isAuthorized)
            {
                await LoadDataAsync();
            }
        }

        // 2. Lấy danh sách khách hàng
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        "customers");

                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

                string rank = customer.MembershipRank?.Trim() ?? "Chuẩn";
                if (string.Equals(rank, "Thường", StringComparison.OrdinalIgnoreCase))
                {
                    rank = "Chuẩn";
                }

                int rankIndex = cboMembershipRank.Items.IndexOf(rank);
                cboMembershipRank.SelectedIndex = rankIndex >= 0 ? rankIndex : 0;
            }
        }

        // 5. Kiểm tra dữ liệu nhập
        private bool ValidateInputs()
        {
            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên khách hàng!");
                txtCustomerName.Focus();
                return false;
            }

            if (customerName.Length < 2 || customerName.Length > 100)
            {
                MessageBox.Show(
                    "Tên khách hàng phải từ 2 đến 100 ký tự!");
                txtCustomerName.Focus();
                return false;
            }

            string phone = txtPhoneNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show(
                    "Vui lòng nhập số điện thoại!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (txtAddress.Text.Trim().Length > 200)
            {
                MessageBox.Show(
                    "Địa chỉ không được vượt quá 200 ký tự!");
                txtAddress.Focus();
                return false;
            }

            if (!int.TryParse(
                txtRewardPoints.Text, out int points)
                || points < 0
                || points > 1000000)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải là số nguyên từ 0 đến 1.000.000!");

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
                using var client = GetAuthenticatedClient();
                using var response = await client
                    .PostAsJsonAsync("customers", customer);

                // Kiểm tra trùng số điện thoại
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Số điện thoại đã tồn tại!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể thêm khách hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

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
            // 1. Kiểm tra quyền cập nhật
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền cập nhật khách hàng!",
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 2. Kiểm tra khách hàng được chọn
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!");

                return;
            }

            // 3. Kiểm tra dữ liệu đầu vào
            if (!ValidateInputs())
                return;

            // 4. Lấy thông tin khách hàng
            var customer = GetCustomerFromInputs(id);

            try
            {
                // 5. Tạo HttpClient có JWT Token
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .PutAsJsonAsync(
                        $"customers/{id}", customer);

                // 6. Kiểm tra quyền từ Backend
                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền cập nhật khách hàng!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 7. Kiểm tra trùng số điện thoại
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Số điện thoại đã tồn tại!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể cập nhật khách hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 8. Thông báo thành công
                MessageBox.Show(
                    "Cập nhật khách hàng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // 9. Tải lại dữ liệu và xóa ô nhập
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
            // Kiểm tra quyền người dùng
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa khách hàng!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra mã khách hàng
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!");

                return;
            }

            // Xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa khách hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // Gọi API có đính kèm JWT Token
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .DeleteAsync($"customers/{id}");

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền xóa khách hàng!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        await ApiClientService.ExtractErrorMessageAsync(
                            response, "Không thể xóa khách hàng!"),
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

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
                using var client = GetAuthenticatedClient();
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
                = "Chuẩn";
        }
    }
}
