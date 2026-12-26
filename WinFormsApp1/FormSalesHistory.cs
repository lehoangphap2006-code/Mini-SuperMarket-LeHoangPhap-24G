using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormSalesHistory : Form
    {
        private readonly DateTimePicker _fromDate = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker _toDate = new() { Format = DateTimePickerFormat.Short };
        private readonly DataGridView _ordersGrid = new();
        private readonly DataGridView _detailsGrid = new();
        private readonly Label _summary = new() { AutoSize = true, Text = "Đang tải lịch sử bán hàng..." };
        private readonly Label _pageLabel = new() { AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };
        private readonly Button _previousPage = new() { Text = "Trang trước", Width = 100, Height = 32 };
        private readonly Button _nextPage = new() { Text = "Trang sau", Width = 100, Height = 32 };
        private int _page = 1;
        private const int PageSize = 50;

        public FormSalesHistory()
        {
            Text = "Lịch sử bán hàng";
            BackColor = Color.FromArgb(244, 245, 247);
            _fromDate.Value = DateTime.Today.AddDays(-30);
            _toDate.Value = DateTime.Today;
            BuildLayout();
            Load += async (_, _) => await LoadSalesAsync();
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            Controls.Add(root);

            var filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            filters.Controls.Add(new Label
            {
                Text = "Từ ngày:",
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            });
            filters.Controls.Add(_fromDate);
            filters.Controls.Add(new Label
            {
                Text = "Đến ngày:",
                AutoSize = true,
                Padding = new Padding(8, 8, 0, 0)
            });
            filters.Controls.Add(_toDate);
            var search = new Button { Text = "Lọc lịch sử", Width = 110, Height = 30 };
            search.Click += async (_, _) =>
            {
                _page = 1;
                await LoadSalesAsync();
            };
            filters.Controls.Add(search);
            root.Controls.Add(filters, 0, 0);

            _summary.Dock = DockStyle.Fill;
            _summary.TextAlign = ContentAlignment.MiddleLeft;
            _summary.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            _summary.ForeColor = Color.FromArgb(35, 44, 64);
            root.Controls.Add(_summary, 0, 1);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                FixedPanel = FixedPanel.Panel2
            };
            ConfigureGrid(_ordersGrid);
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.OrderCode), "Mã hóa đơn", 18));
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.CreatedDate), "Ngày giờ", 22, "dd/MM/yyyy HH:mm"));
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.CustomerName), "Khách hàng", 22));
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.TotalItems), "Số lượng", 12, "N0"));
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.FinalAmount), "Tổng tiền", 16, "N0"));
            _ordersGrid.Columns.Add(TextColumn(nameof(SalesOrderDto.RewardPoints), "Điểm", 10, "N0"));
            _ordersGrid.SelectionChanged += (_, _) => ShowSelectedOrderDetails();
            split.Panel1.Controls.Add(_ordersGrid);

            ConfigureGrid(_detailsGrid);
            _detailsGrid.Columns.Add(TextColumn(nameof(SalesOrderDetailDto.ProductName), "Sản phẩm", 38));
            _detailsGrid.Columns.Add(TextColumn(nameof(SalesOrderDetailDto.Quantity), "Số lượng", 14, "N0"));
            _detailsGrid.Columns.Add(TextColumn(nameof(SalesOrderDetailDto.UnitPrice), "Đơn giá", 20, "N0"));
            _detailsGrid.Columns.Add(TextColumn(nameof(SalesOrderDetailDto.LineTotal), "Thành tiền", 28, "N0"));
            split.Panel2.Controls.Add(_detailsGrid);
            root.Controls.Add(split, 0, 2);

            var pagination = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 0)
            };
            _previousPage.Enabled = false;
            _previousPage.Click += async (_, _) =>
            {
                if (_page > 1)
                {
                    _page--;
                    await LoadSalesAsync();
                }
            };
            _nextPage.Enabled = false;
            _nextPage.Click += async (_, _) =>
            {
                _page++;
                await LoadSalesAsync();
            };
            pagination.Controls.Add(_previousPage);
            pagination.Controls.Add(_pageLabel);
            _pageLabel.Padding = new Padding(12, 8, 12, 0);
            pagination.Controls.Add(_nextPage);
            root.Controls.Add(pagination, 0, 3);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersHeight = 36;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 243, 248);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 44, 64);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.GridColor = Color.FromArgb(226, 232, 240);
        }

        private static DataGridViewTextBoxColumn TextColumn(
            string propertyName,
            string header,
            float fillWeight,
            string? format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                DataPropertyName = propertyName,
                HeaderText = header,
                FillWeight = fillWeight,
                MinimumWidth = 60
            };
            if (format != null)
                column.DefaultCellStyle.Format = format;
            return column;
        }

        private async Task LoadSalesAsync()
        {
            if (SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show("Lịch sử này chỉ dành cho tài khoản thu ngân.",
                    "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_fromDate.Value.Date > _toDate.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.",
                    "Khoảng ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _summary.Text = "Đang tải lịch sử bán hàng...";
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                string from = _fromDate.Value.ToString("yyyy-MM-dd");
                string to = _toDate.Value.ToString("yyyy-MM-dd");
                string url = $"orders/my-sales?fromDate={from}&toDate={to}&page={_page}&pageSize={PageSize}";
                var result = await client.GetFromJsonAsync<SalesHistoryPageDto>(url)
                    ?? throw new InvalidOperationException("Máy chủ không trả về lịch sử bán hàng.");

                _ordersGrid.DataSource = result.Data;
                _summary.Text = result.TotalOrders == 0
                    ? "Không có hóa đơn trong khoảng ngày đã chọn."
                    : $"Thu ngân: {SessionManager.CurrentUsername}    |    "
                        + $"Tổng hóa đơn: {result.TotalOrders:N0}    |    "
                        + $"Doanh thu trang này: {result.Data.Sum(order => order.FinalAmount):N0} đ";
                int totalPages = Math.Max(1, (int)Math.Ceiling(result.TotalOrders / (double)PageSize));
                _pageLabel.Text = $"Trang {_page} / {totalPages}";
                _previousPage.Enabled = _page > 1;
                _nextPage.Enabled = _page < totalPages;
                if (result.Data.Count > 0)
                    _ordersGrid.Rows[0].Selected = true;
                else
                    _detailsGrid.DataSource = null;
            }
            catch (Exception ex)
            {
                _summary.Text = "Không thể tải lịch sử bán hàng.";
                MessageBox.Show("Lỗi tải lịch sử bán hàng: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSelectedOrderDetails()
        {
            if (_ordersGrid.CurrentRow?.DataBoundItem is SalesOrderDto order)
                _detailsGrid.DataSource = order.Items;
        }

        private sealed class SalesHistoryPageDto
        {
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalOrders { get; set; }
            public List<SalesOrderDto> Data { get; set; } = new();
        }

        private sealed class SalesOrderDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public decimal FinalAmount { get; set; }
            public int RewardPoints { get; set; }
            public List<SalesOrderDetailDto> Items { get; set; } = new();
        }

        private sealed class SalesOrderDetailDto
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}
