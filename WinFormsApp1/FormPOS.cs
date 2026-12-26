using System.ComponentModel;
using System.Drawing;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormPOS : Form
    {
        private readonly BindingList<CartItem> _cart = new();
        private readonly List<ProductLookup> _allProducts = new();
        private readonly DataGridView _grid = new();
        private readonly DataGridView _productGrid = new();
        private readonly TabControl _leftTabs = new();
        private readonly TabPage _productsTab = new("Sản phẩm");
        private readonly TabPage _cartTab = new("Giỏ hàng (0)");
        private readonly TextBox _productSearch = new();
        private readonly Label _productStatus = new() { Text = "Đang tải danh sách sản phẩm...", AutoSize = true };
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
            Load += async (_, _) => await LoadProductsAsync();
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            Controls.Add(layout);

            var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 0, 12, 0) };
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(left, 0, 0);

            var scan = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            scan.Controls.Add(new Label { Text = "Quét/nhập mã vạch:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            _barcode.Width = 280;
            _barcode.PlaceholderText = "Nhập barcode rồi nhấn Enter";
            _barcode.KeyDown += Barcode_KeyDown;
            scan.Controls.Add(_barcode);
            left.Controls.Add(scan, 0, 0);

            _leftTabs.Dock = DockStyle.Fill;
            _leftTabs.TabPages.Add(_productsTab);
            _leftTabs.TabPages.Add(_cartTab);
            left.Controls.Add(_leftTabs, 0, 1);

            var productLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 8, 0, 0) };
            productLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            productLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _productsTab.Controls.Add(productLayout);
            var productToolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            _productSearch.Width = 220;
            _productSearch.PlaceholderText = "Tìm tên hoặc mã vạch";
            _productSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; FilterProducts(); } };
            productToolbar.Controls.Add(_productSearch);
            var searchButton = new Button { Text = "Tìm", Width = 64, Height = 30 };
            searchButton.Click += (_, _) => FilterProducts();
            productToolbar.Controls.Add(searchButton);
            var refreshButton = new Button { Text = "Tải lại", Width = 76, Height = 30 };
            refreshButton.Click += async (_, _) => await LoadProductsAsync();
            productToolbar.Controls.Add(refreshButton);
            var addProductButton = new Button { Text = "Thêm vào giỏ", Width = 112, Height = 30 };
            addProductButton.Click += (_, _) => AddSelectedProductToCart();
            productToolbar.Controls.Add(addProductButton);
            productLayout.Controls.Add(productToolbar, 0, 0);

            ConfigureGrid(_productGrid);
            _productGrid.AutoGenerateColumns = false;
            _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductLookup.Barcode), HeaderText = "Mã vạch", FillWeight = 22 });
            _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductLookup.ProductName), HeaderText = "Sản phẩm", FillWeight = 38 });
            _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductLookup.Price), HeaderText = "Đơn giá", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductLookup.StockQuantity), HeaderText = "Tồn kho", FillWeight = 12 });
            _productGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) AddSelectedProductToCart(); };
            var productArea = new Panel { Dock = DockStyle.Fill };
            productArea.Controls.Add(_productGrid);
            _productGrid.Dock = DockStyle.Fill;
            _productStatus.Dock = DockStyle.Bottom;
            _productStatus.Height = 28;
            _productStatus.TextAlign = ContentAlignment.MiddleLeft;
            _productStatus.ForeColor = Color.FromArgb(75, 85, 99);
            productArea.Controls.Add(_productStatus);
            _productStatus.BringToFront();
            productLayout.Controls.Add(productArea, 0, 1);

            ConfigureGrid(_grid);
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductId), HeaderText = "Mã SP", FillWeight = 12 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductName), HeaderText = "Tên sản phẩm", FillWeight = 34 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.UnitPrice), HeaderText = "Đơn giá", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.Quantity), HeaderText = "SL", FillWeight = 10 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.TotalPrice), HeaderText = "Thành tiền", FillWeight = 20, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            _grid.DataSource = _cart;
            _cartTab.Controls.Add(_grid);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 11, Padding = new Padding(12) };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
            layout.Controls.Add(right, 1, 0);
            right.Controls.Add(new Label { Text = "Khách hàng thành viên (SĐT)", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            _customerPhone.Dock = DockStyle.Fill;
            _customerPhone.PlaceholderText = "Nhập số điện thoại";
            right.Controls.Add(_customerPhone, 0, 1);
            _customerPhone.TextChanged += async (_, _) => await FindCustomerAsync();
            _customerName.Dock = DockStyle.Fill;
            _customerName.TextAlign = ContentAlignment.MiddleLeft;
            _customerName.ForeColor = Color.FromArgb(65, 75, 95);
            right.Controls.Add(_customerName, 0, 2);
            right.Controls.Add(new Label { Text = "Tổng thanh toán", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            _total.Dock = DockStyle.Fill;
            _total.AutoSize = false;
            _total.TextAlign = ContentAlignment.MiddleLeft;
            _total.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            _total.ForeColor = Color.FromArgb(35, 125, 75);
            right.Controls.Add(_total, 0, 4);
            right.Controls.Add(new Label { Text = "Tiền khách đưa", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
            _cashReceived.Dock = DockStyle.Fill;
            _cashReceived.TextChanged += (_, _) => CalculateChange();
            right.Controls.Add(_cashReceived, 0, 6);
            right.Controls.Add(new Label { Text = "Tiền thừa", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 7);
            _change.Dock = DockStyle.Fill;
            _change.TextAlign = ContentAlignment.MiddleLeft;
            right.Controls.Add(_change, 0, 8);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            var checkout = new Button { Text = "THANH TOÁN (F9)", Width = 260, Height = 42, BackColor = Color.FromArgb(35, 125, 75), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            checkout.Click += Checkout_Click;
            var clear = new Button { Text = "HỦY GIỎ HÀNG", Width = 260, Height = 38, BackColor = Color.FromArgb(180, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            clear.Click += (_, _) => ClearSale();
            actions.Controls.Add(checkout);
            actions.Controls.Add(clear);
            right.Controls.Add(actions, 0, 10);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 243, 248);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 44, 64);
            grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 44, 64);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 34;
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
                AddProductToCart(product);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tra cứu mã vạch: " + ex.Message); }
        }

        private async Task LoadProductsAsync()
        {
            _productStatus.Text = "Đang tải danh sách sản phẩm...";
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var products = await client.GetFromJsonAsync<List<ProductLookup>>("products");
                if (products == null)
                    throw new InvalidOperationException("Máy chủ không trả về danh sách sản phẩm.");

                _allProducts.Clear();
                _allProducts.AddRange(products);
                FilterProducts();
                _productStatus.Text = _allProducts.Count == 0
                    ? "Chưa có sản phẩm trong danh mục. Vui lòng liên hệ quản lý kho."
                    : $"Đã tải {_allProducts.Count} sản phẩm. Nhấp đúp vào một dòng để thêm vào giỏ.";
                _barcode.Focus();
            }
            catch (Exception ex)
            {
                _productStatus.Text = "Không tải được danh sách sản phẩm.";
                MessageBox.Show("Không thể tải sản phẩm cho quầy thu ngân: " + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterProducts()
        {
            string keyword = _productSearch.Text.Trim();
            var filtered = string.IsNullOrEmpty(keyword)
                ? _allProducts
                : _allProducts.Where(product => product.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || product.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            _productGrid.DataSource = filtered.ToList();
            if (_allProducts.Count > 0)
                _productStatus.Text = $"Hiển thị {filtered.Count} / {_allProducts.Count} sản phẩm. Nhấp đúp vào một dòng để thêm vào giỏ.";
        }

        private void AddSelectedProductToCart()
        {
            if (_productGrid.CurrentRow?.DataBoundItem is ProductLookup product)
                AddProductToCart(product);
        }

        private void AddProductToCart(ProductLookup product)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Sản phẩm đã hết hàng!");
                return;
            }

            var existing = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
            if (existing != null)
            {
                if (existing.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show("Số lượng vượt tồn kho!");
                    return;
                }
                existing.Quantity++;
                _grid.Refresh();
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    StockQuantity = product.StockQuantity,
                    Quantity = 1
                });
            }

            _leftTabs.SelectedTab = _cartTab;
            _barcode.Focus();
            CalculateChange();
        }

        private void ClearSale()
        {
            _cart.Clear();
            _customerPhone.Clear();
            _cashReceived.Clear();
            _leftTabs.SelectedTab = _productsTab;
            _barcode.Focus();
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
            _cartTab.Text = $"Giỏ hàng ({_cart.Count})";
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
                MessageBox.Show($"Thanh toán thành công!\nHóa đơn: {result?.OrderCode}\nTổng tiền: {result?.FinalAmount:N0} đ\nĐiểm nhận: {result?.RewardPointsAdded}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearSale();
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
            public string Barcode { get; set; } = string.Empty;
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
            public int RewardPointsAdded { get; set; }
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
