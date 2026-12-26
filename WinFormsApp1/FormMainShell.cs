using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormMainShell : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(24, 30, 48);
        private static readonly Color ActiveColor = Color.FromArgb(41, 100, 180);
        private readonly Panel _sidebar = new();
        private readonly Panel _header = new();
        private readonly Panel _content = new();
        private readonly Label _title = new();
        private readonly Label _userInfo = new();
        private readonly List<Button> _menuButtons = new();
        private Form? _activeForm;

        private readonly Button _posButton = new() { Text = "Bán hàng (POS)" };
        private readonly Button _categoryButton = new() { Text = "Quản lý danh mục" };
        private readonly Button _productButton = new() { Text = "Quản lý sản phẩm" };
        private readonly Button _customerButton = new() { Text = "Quản lý khách hàng" };
        private readonly Button _salesHistoryButton = new() { Text = "Lịch sử bán hàng" };
        private readonly Button _reportsButton = new() { Text = "Báo cáo doanh thu" };
        private readonly Button _usersButton = new() { Text = "Quản trị tài khoản" };
        private readonly Button _logoutButton = new() { Text = "Đăng xuất" };

        public FormMainShell()
        {
            Text = "Zen Mart | Quản lý cửa hàng bán lẻ";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 650);
            Size = new Size(1280, 760);
            BackColor = Color.FromArgb(244, 245, 247);
            BuildLayout();
            ApplyRolePermissions(SessionManager.CurrentRole);
            Shown += (_, _) => OpenDefaultScreenByRole();
        }

        private void BuildLayout()
        {
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 230;
            _sidebar.BackColor = SidebarColor;
            _sidebar.Padding = new Padding(12, 14, 12, 8);

            var logo = new Label
            {
                Text = "ZEN MART",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 62,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _sidebar.Controls.Add(logo);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 58 };
            _sidebar.Controls.Add(footer);
            ConfigureButton(_logoutButton, footer);
            _logoutButton.Dock = DockStyle.Fill;
            _logoutButton.Click += Logout_Click;

            var menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 12, 0, 0)
            };
            _sidebar.Controls.Add(menu);
            menu.BringToFront();

            AddMenuButton(menu, _posButton, "Bán hàng (POS)", Pos_Click);
            AddMenuButton(menu, _categoryButton, "Quản lý danh mục", Category_Click);
            AddMenuButton(menu, _productButton, "Quản lý sản phẩm", Product_Click);
            AddMenuButton(menu, _customerButton, "Quản lý khách hàng", Customer_Click);
            AddMenuButton(menu, _salesHistoryButton, "LỊCH SỬ BÁN HÀNG", SalesHistory_Click);
            AddMenuButton(menu, _reportsButton, "Báo cáo doanh thu", Reports_Click);
            AddMenuButton(menu, _usersButton, "Quản trị tài khoản", Users_Click);

            var workspace = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
            Controls.Add(workspace);
            Controls.Add(_sidebar);

            _header.Dock = DockStyle.Top;
            _header.Height = 64;
            _header.BackColor = Color.White;
            _header.Padding = new Padding(22, 8, 24, 8);
            workspace.Controls.Add(_content);
            workspace.Controls.Add(_header);

            _title.AutoSize = true;
            _title.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            _title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            _title.ForeColor = Color.FromArgb(35, 44, 64);
            _title.Dock = DockStyle.Left;
            _header.Controls.Add(_title);

            _userInfo.AutoSize = true;
            _userInfo.Text = $"Xin chào: {SessionManager.CurrentFullName} ({SessionManager.CurrentRole})";
            _userInfo.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            _userInfo.ForeColor = Color.FromArgb(75, 85, 99);
            _userInfo.Dock = DockStyle.Right;
            _header.Controls.Add(_userInfo);

            _content.Dock = DockStyle.Fill;
            _content.Padding = new Padding(18);
            _content.BackColor = Color.FromArgb(244, 245, 247);
        }

        private void AddMenuButton(FlowLayoutPanel menu, Button button, string text, EventHandler handler)
        {
            button.Text = text;
            button.Width = 202;
            button.Height = 46;
            ConfigureButton(button, menu);
            button.Click += handler;
            menu.Controls.Add(button);
            _menuButtons.Add(button);
        }

        private static void ConfigureButton(Button button, Control parent)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = SidebarColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            button.Parent = parent;
        }

        private void ApplyRolePermissions(string role)
        {
            _posButton.Visible = role == "Admin" || role == "Cashier";
            _categoryButton.Visible = role == "Admin" || role == "Warehouse";
            _productButton.Visible = role == "Admin" || role == "Warehouse";
            _customerButton.Visible = role == "Admin" || role == "Cashier";
            _salesHistoryButton.Visible = role == "Cashier";
            _reportsButton.Visible = role == "Admin";
            _usersButton.Visible = role == "Admin";

            if (role is not ("Admin" or "Cashier" or "Warehouse"))
            {
                MessageBox.Show("Tài khoản chưa được cấp quyền hợp lệ!", "Từ chối truy cập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(Close);
            }
        }

        private void OpenDefaultScreenByRole()
        {
            switch (SessionManager.CurrentRole)
            {
                case "Admin": Category_Click(this, EventArgs.Empty); break;
                case "Cashier": Pos_Click(this, EventArgs.Empty); break;
                case "Warehouse": Product_Click(this, EventArgs.Empty); break;
            }
        }

        private void OpenChildForm(Form childForm, string title, Button button)
        {
            if (_activeForm != null)
            {
                _content.Controls.Remove(_activeForm);
                _activeForm.Close();
                _activeForm.Dispose();
            }

            foreach (var menuButton in _menuButtons)
                menuButton.BackColor = SidebarColor;
            button.BackColor = ActiveColor;
            _activeForm = childForm;
            _title.Text = title;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            _content.Controls.Clear();
            _content.Controls.Add(childForm);
            childForm.Show();
        }

        private void Pos_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Cashier")) return;
            OpenChildForm(new FormPOS(), "BÁN HÀNG & THU NGÂN (POS)", _posButton);
        }

        private void Category_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Warehouse")) return;
            OpenChildForm(new FromCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", _categoryButton);
        }

        private void Product_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Warehouse")) return;
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & KHO HÀNG", _productButton);
        }

        private void Customer_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Cashier")) return;
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", _customerButton);
        }

        private void SalesHistory_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Cashier") return;
            OpenChildForm(new FormSalesHistory(), "LỊCH SỬ BÁN HÀNG", _salesHistoryButton);
        }

        private void Reports_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", _reportsButton);
        }

        private void Users_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin") return;
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN & PHÂN QUYỀN", _usersButton);
        }

        private void Logout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _activeForm?.Close();
            SessionManager.ClearSession();
            Close();
        }
    }
}
