using System.ComponentModel;
using System.Drawing;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormPOS : Form
    {
        private readonly BindingList<CartItem> _cart = new();
        private readonly DataGridView _grid = new();
        private readonly TextBox _barcode = new();
        private readonly TextBox _customerPhone = new();
        private readonly TextBox _cashReceived = new();
        private readonly Label _customerName = new() { Text = "Khách lẻ hoặc nhập SĐT để tích điểm" };
        private readonly Label _total = new() { Text = "0 đ" };
        private readonly Label _change = new() { Text = "0 đ" };

        public FormPOS()
        {
            Text = "Quầy thanh toán POS";
            BackColor = Color.White;
            BuildLayout();
            _cart.ListChanged += (_, _) => RefreshCart();
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            Controls.Add(layout);

            var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
            layout.Controls.Add(left, 0, 0);
            var scan = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
            scan.Controls.Add(new Label { Text = "Quét/nhập mã vạch:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            _barcode.Width = 280;
            _barcode.PlaceholderText = "Nhập barcode rồi nhấn Enter";
            _barcode.KeyDown += Barcode_KeyDown;
            scan.Controls.Add(_barcode);
            left.Controls.Add(scan);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductId), HeaderText = "Mã SP", Width = 60 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductName), HeaderText = "Sản phẩm" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.UnitPrice), HeaderText = "Đơn giá" });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.Quantity), HeaderText = "SL", Width = 45 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.TotalPrice), HeaderText = "Thành tiền" });
            _grid.DataSource = _cart;
            left.Controls.Add(_grid);
            scan.BringToFront();

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 11, Padding = new Padding(12) };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(right, 1, 0);
            right.Controls.Add(new Label { Text = "Khách hàng thành viên (SĐT)", AutoSize = true }, 0, 0);
            _customerPhone.Dock = DockStyle.Fill;
            _customerPhone.PlaceholderText = "Nhập số điện thoại";
            right.Controls.Add(_customerPhone, 0, 1);
            _customerPhone.TextChanged += async (_, _) => await FindCustomerAsync();
            _customerName.Dock = DockStyle.Fill;
            _customerName.TextAlign = ContentAlignment.MiddleLeft;
            _customerName.ForeColor = Color.FromArgb(65, 75, 95);
            right.Controls.Add(_customerName, 0, 2);
            right.Controls.Add(new Label { Text = "Tổng thanh toán", AutoSize = true }, 0, 3);
            _total.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            _total.ForeColor = Color.FromArgb(35, 125, 75);
            right.Controls.Add(_total, 0, 4);
            right.Controls.Add(new Label { Text = "Tiền khách đưa", AutoSize = true }, 0, 5);
            _cashReceived.Dock = DockStyle.Fill;
            _cashReceived.TextChanged += (_, _) => CalculateChange();
            right.Controls.Add(_cashReceived, 0, 6);
            right.Controls.Add(new Label { Text = "Tiền thừa", AutoSize = true }, 0, 7);
            _change.Dock = DockStyle.Fill;
            right.Controls.Add(_change, 0, 8);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 100, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            var checkout = new Button { Text = "THANH TOÁN (F9)", Width = 240, Height = 42, BackColor = Color.FromArgb(35, 125, 75), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            checkout.Click += Checkout_Click;
            var clear = new Button { Text = "HỦY GIỎ HÀNG", Width = 240, Height = 38, BackColor = Color.FromArgb(180, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            clear.Click += (_, _) => { _cart.Clear(); _customerPhone.Clear(); _cashReceived.Clear(); };
            actions.Controls.Add(checkout);
            actions.Controls.Add(clear);
            right.Controls.Add(actions, 0, 9);
        }

        private async void Barcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string barcode = _barcode.Text.Trim();
            _barcode.Clear();
            if (barcode.Length == 0) return;
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Không tìm thấy sản phẩm!"));
                    return;
                }
                var product = await response.Content.ReadFromJsonAsync<ProductLookup>();
                if (product == null) return;
                var existing = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
                if (existing != null)
                {
                    if (existing.Quantity >= product.StockQuantity) { MessageBox.Show("Số lượng vượt tồn kho!"); return; }
                    existing.Quantity++;
                    _grid.Refresh();
                }
                else
                {
                    if (product.StockQuantity <= 0) { MessageBox.Show("Sản phẩm đã hết hàng!"); return; }
                    _cart.Add(new CartItem { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, StockQuantity = product.StockQuantity, Quantity = 1 });
                }
                CalculateChange();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tra cứu mã vạch: " + ex.Message); }
        }

        private async Task FindCustomerAsync()
        {
            string phone = _customerPhone.Text.Trim();
            if (phone.Length < 10) { _customerName.Text = "Khách lẻ hoặc nhập SĐT để tích điểm"; return; }
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerLookup>>("customers/search?keyword=" + Uri.EscapeDataString(phone));
                var customer = customers?.FirstOrDefault(item => item.PhoneNumber == phone);
                _customerName.Text = customer == null
                    ? "Không tìm thấy khách hàng thành viên"
                    : $"{customer.CustomerName} | Hạng {customer.MembershipRank} | {customer.RewardPoints} điểm";
            }
            catch (Exception ex) { _customerName.Text = "Không thể tra cứu khách hàng: " + ex.Message; }
        }

        private decimal Total => _cart.Sum(item => item.TotalPrice);

        private void RefreshCart()
        {
            _total.Text = $"{Total:N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            _total.Text = $"{Total:N0} đ";
            if (decimal.TryParse(_cashReceived.Text, out decimal received))
            {
                decimal change = received - Total;
                _change.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền";
                _change.ForeColor = change >= 0 ? Color.Black : Color.Firebrick;
            }
            else _change.Text = "0 đ";
        }

        private async void Checkout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show("Giỏ hàng đang trống!"); return; }
            if (!decimal.TryParse(_cashReceived.Text, out decimal received) || received < Total) { MessageBox.Show("Tiền khách đưa chưa đủ!"); _cashReceived.Focus(); return; }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client.PostAsJsonAsync("orders/checkout", new
                {
                    CustomerPhone = _customerPhone.Text.Trim(),
                    Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
                });
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Thanh toán thất bại!"));
                    return;
                }
                var result = await response.Content.ReadFromJsonAsync<CheckoutResponse>();
                MessageBox.Show($"Thanh toán thành công!\nHóa đơn: {result?.OrderCode}\nTổng tiền: {result?.FinalAmount:N0} đ\nĐiểm nhận: {result?.RewardPoints}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear(); _customerPhone.Clear(); _cashReceived.Clear();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thanh toán: " + ex.Message); }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9) { Checkout_Click(this, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private sealed class ProductLookup
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int StockQuantity { get; set; }
        }

        private sealed class CustomerLookup
        {
            public string CustomerName { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string MembershipRank { get; set; } = string.Empty;
            public int RewardPoints { get; set; }
        }

        private sealed class CheckoutResponse
        {
            public string OrderCode { get; set; } = string.Empty;
            public decimal FinalAmount { get; set; }
            public int RewardPoints { get; set; }
        }

        private sealed class CartItem : INotifyPropertyChanged
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public int StockQuantity { get; set; }
            private int _quantity;
            public int Quantity { get => _quantity; set { _quantity = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity))); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalPrice))); } }
            public decimal TotalPrice => UnitPrice * Quantity;
            public event PropertyChangedEventHandler? PropertyChanged;
        }
    }
}
