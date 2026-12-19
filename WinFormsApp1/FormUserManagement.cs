using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormUserManagement : Form
    {
        private readonly DataGridView _grid = new();
        private readonly TextBox _username = new();
        private readonly TextBox _fullName = new();
        private readonly TextBox _password = new();
        private readonly ComboBox _role = new();
        private int? _selectedUserId;

        public FormUserManagement()
        {
            Text = "Quản trị tài khoản";
            BuildLayout();
            Load += async (_, _) => await LoadUsersAsync();
        }

        private void BuildLayout()
        {
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 650, FixedPanel = FixedPanel.Panel2 };
            Controls.Add(split);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not UserRow user) return;
                _selectedUserId = user.UserId;
                _username.Text = user.Username;
                _fullName.Text = user.FullName;
                _role.SelectedItem = user.Role;
                _password.Clear();
                _password.PlaceholderText = "Mật khẩu mới nếu đặt lại";
            };
            split.Panel1.Controls.Add(_grid);

            var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, Padding = new Padding(14) };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddField(form, 0, "Tài khoản", _username);
            AddField(form, 1, "Họ và tên", _fullName);
            _password.UseSystemPasswordChar = true;
            AddField(form, 2, "Mật khẩu", _password);
            _role.DropDownStyle = ComboBoxStyle.DropDownList;
            _role.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            _role.SelectedIndex = 1;
            AddField(form, 3, "Vai trò", _role);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            AddAction(buttons, "Tạo tài khoản", Create_Click);
            AddAction(buttons, "Đặt lại mật khẩu", ResetPassword_Click);
            AddAction(buttons, "Khóa / Mở khóa", ToggleStatus_Click);
            AddAction(buttons, "Làm mới", async (_, _) => { ClearFields(); await LoadUsersAsync(); });
            form.Controls.Add(buttons, 1, 4);
            split.Panel2.Controls.Add(form);
        }

        private static void AddField(TableLayoutPanel panel, int row, string title, Control control)
        {
            panel.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private static void AddAction(FlowLayoutPanel panel, string title, EventHandler handler)
        {
            var button = new Button { Text = title, Width = 230, Height = 38, Margin = new Padding(0, 4, 0, 4) };
            button.Click += handler;
            panel.Controls.Add(button);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                _grid.DataSource = await client.GetFromJsonAsync<List<UserRow>>("users") ?? new();
            }
            catch (Exception ex) { MessageBox.Show("Không thể tải tài khoản: " + ex.Message); }
        }

        private async void Create_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_fullName.Text) || _password.Text.Length < 6)
            {
                MessageBox.Show("Nhập tài khoản, họ tên và mật khẩu tối thiểu 6 ký tự!");
                return;
            }
            await SendAsync(client => client.PostAsJsonAsync("users", new
            {
                Username = _username.Text.Trim(), FullName = _fullName.Text.Trim(),
                Password = _password.Text, Role = _role.SelectedItem?.ToString() ?? "Cashier"
            }), "Tạo tài khoản thành công!");
        }

        private async void ResetPassword_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null) { MessageBox.Show("Chọn tài khoản cần đặt lại mật khẩu!"); return; }
            if (_password.Text.Length < 6) { MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!"); return; }
            await SendAsync(client => client.PutAsJsonAsync($"users/{_selectedUserId}/password", new { Password = _password.Text }), "Đặt lại mật khẩu thành công!");
        }

        private async void ToggleStatus_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null) { MessageBox.Show("Chọn tài khoản cần khóa hoặc mở khóa!"); return; }
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client.PatchAsync($"users/{_selectedUserId}/status", null);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Không thể thay đổi trạng thái tài khoản!"));
                    return;
                }
                await LoadUsersAsync();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi cập nhật trạng thái: " + ex.Message); }
        }

        private async Task SendAsync(Func<HttpClient, Task<HttpResponseMessage>> send, string success)
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await send(client);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Không thể thực hiện thao tác!"));
                    return;
                }
                MessageBox.Show(success);
                ClearFields();
                await LoadUsersAsync();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi quản trị tài khoản: " + ex.Message); }
        }

        private void ClearFields()
        {
            _selectedUserId = null;
            _username.Clear(); _fullName.Clear(); _password.Clear(); _password.PlaceholderText = string.Empty;
            _role.SelectedItem = "Cashier";
        }

        private sealed class UserRow
        {
            public int UserId { get; set; }
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }
    }
}
