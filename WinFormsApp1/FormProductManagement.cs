using System.Net;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormProductManagement : Form
    {
        private readonly DataGridView _grid = new();
        private readonly TextBox _id = new();
        private readonly TextBox _barcode = new();
        private readonly TextBox _name = new();
        private readonly NumericUpDown _price = new();
        private readonly NumericUpDown _stock = new();
        private readonly ComboBox _category = new();
        private readonly ComboBox _filterCategory = new();
        private readonly TextBox _searchBarcode = new();
        private readonly SplitContainer _split = new();

        public FormProductManagement()
        {
            Text = "Quản lý sản phẩm";
            BackColor = Color.White;
            BuildLayout();
            Load += FormProductManagement_Load;
        }

        private void BuildLayout()
        {
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(8), WrapContents = false };
            top.Controls.Add(new Label { Text = "Mã vạch:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            _searchBarcode.Width = 190;
            top.Controls.Add(_searchBarcode);
            top.Controls.Add(new Label { Text = "Danh mục:", AutoSize = true, Padding = new Padding(8, 8, 0, 0) });
            _filterCategory.Width = 210;
            _filterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            top.Controls.Add(_filterCategory);
            var search = new Button { Text = "Tìm / Lọc", Width = 100 };
            search.Click += async (_, _) => await LoadProductsAsync();
            top.Controls.Add(search);
            var refresh = new Button { Text = "Tải lại", Width = 85 };
            refresh.Click += async (_, _) => { _searchBarcode.Clear(); _filterCategory.SelectedIndex = 0; await LoadProductsAsync(); };
            top.Controls.Add(refresh);
            Controls.Add(top);

            _split.Dock = DockStyle.Fill;
            _split.Orientation = Orientation.Vertical;
            _split.FixedPanel = FixedPanel.Panel2;
            _split.SizeChanged += (_, _) => AdjustSplitDistance();
            Controls.Add(_split);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;
            _grid.ColumnHeadersVisible = true;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 243, 248);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 44, 64);
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            _grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            _grid.GridColor = Color.FromArgb(226, 232, 240);
            _grid.RowTemplate.Height = 34;
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.ProductId),
                HeaderText = "ID",
                FillWeight = 8,
                MinimumWidth = 42
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.Barcode),
                HeaderText = "Mã vạch",
                FillWeight = 19,
                MinimumWidth = 96
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.ProductName),
                HeaderText = "Tên sản phẩm",
                FillWeight = 30,
                MinimumWidth = 120
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.Price),
                HeaderText = "Đơn giá",
                FillWeight = 14,
                MinimumWidth = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.StockQuantity),
                HeaderText = "Tồn kho",
                FillWeight = 11,
                MinimumWidth = 65
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ProductRowDto.CategoryName),
                HeaderText = "Danh mục",
                FillWeight = 18,
                MinimumWidth = 90
            });
            _grid.CellClick += Grid_CellClick;
            _split.Panel1.Controls.Add(_grid);

            var details = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9, Padding = new Padding(12) };
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 8; i++) details.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddField(details, 0, "Mã sản phẩm", _id);
            _id.ReadOnly = true;
            AddField(details, 1, "Mã vạch", _barcode);
            AddField(details, 2, "Tên sản phẩm", _name);
            _price.Maximum = 1000000000;
            _price.DecimalPlaces = 2;
            AddField(details, 3, "Đơn giá", _price);
            _stock.Maximum = 10000000;
            AddField(details, 4, "Tồn kho", _stock);
            _category.DropDownStyle = ComboBoxStyle.DropDownList;
            AddField(details, 5, "Danh mục", _category);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            foreach (var (text, handler) in new (string, EventHandler)[]
            {
                ("Thêm", Add_Click), ("Cập nhật", Update_Click), ("Xóa", Delete_Click), ("Làm mới", (_, _) => ClearFields())
            })
            {
                var button = new Button { Text = text, Width = 190, Height = 38, Margin = new Padding(0, 4, 0, 4) };
                button.Click += handler;
                actions.Controls.Add(button);
            }
            details.Controls.Add(actions, 1, 6);
            _split.Panel2.Controls.Add(details);
        }

        private void AdjustSplitDistance()
        {
            int availableWidth = _split.ClientSize.Width - _split.SplitterWidth;
            int maximumLeftWidth = availableWidth - _split.Panel2MinSize;
            if (maximumLeftWidth < _split.Panel1MinSize)
                return;

            int preferredLeftWidth = (int)(availableWidth * 0.62);
            _split.SplitterDistance = Math.Clamp(
                preferredLeftWidth, _split.Panel1MinSize, maximumLeftWidth);
        }

        private static void AddField(TableLayoutPanel panel, int row, string label, Control control)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý sản phẩm!");
                Close();
                return;
            }
            AdjustSplitDistance();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            using var client = ApiClientService.CreateAuthenticatedClient();
            var categories = await client.GetFromJsonAsync<List<CategoryLookupDto>>("categories") ?? new();
            _category.DisplayMember = nameof(CategoryLookupDto.CategoryName);
            _category.ValueMember = nameof(CategoryLookupDto.CategoryId);
            _category.DataSource = categories;
            _filterCategory.DisplayMember = nameof(CategoryLookupDto.CategoryName);
            _filterCategory.ValueMember = nameof(CategoryLookupDto.CategoryId);
            _filterCategory.DataSource = new List<CategoryLookupDto> { new() { CategoryId = 0, CategoryName = "Tất cả danh mục" } }
                .Concat(categories).ToList();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var query = new List<string>();
                if (_filterCategory.SelectedValue is int categoryId && categoryId > 0)
                    query.Add($"categoryId={categoryId}");
                if (!string.IsNullOrWhiteSpace(_searchBarcode.Text))
                    query.Add($"barcode={Uri.EscapeDataString(_searchBarcode.Text.Trim())}");
                string endpoint = "products" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
                _grid.DataSource = await client.GetFromJsonAsync<List<ProductRowDto>>(endpoint) ?? new();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not ProductRowDto product) return;
            _id.Text = product.ProductId.ToString();
            _barcode.Text = product.Barcode;
            _name.Text = product.ProductName;
            _price.Value = Math.Min(_price.Maximum, product.Price);
            _stock.Value = Math.Min(_stock.Maximum, product.StockQuantity);
            _category.SelectedValue = product.CategoryId;
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(_barcode.Text) || _barcode.Text.Trim().Length > 50
                || string.IsNullOrWhiteSpace(_name.Text) || _name.Text.Trim().Length > 150
                || _category.SelectedValue is not int categoryId || categoryId <= 0)
            {
                MessageBox.Show("Vui lòng nhập mã vạch, tên sản phẩm và chọn danh mục hợp lệ!");
                return false;
            }
            return true;
        }

        private object CreateRequest() => new
        {
            Barcode = _barcode.Text.Trim(), ProductName = _name.Text.Trim(),
            Price = _price.Value, StockQuantity = (int)_stock.Value,
            CategoryId = (int)_category.SelectedValue!
        };

        private async void Add_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields()) return;
            await SendAsync(client => client.PostAsJsonAsync("products", CreateRequest()), "Thêm sản phẩm thành công!");
        }

        private async void Update_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_id.Text, out int id) || !ValidateFields())
            {
                if (string.IsNullOrEmpty(_id.Text)) MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!");
                return;
            }
            await SendAsync(client => client.PutAsJsonAsync($"products/{id}", CreateRequest()), "Cập nhật sản phẩm thành công!");
        }

        private async void Delete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_id.Text, out int id)) { MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!"); return; }
            if (MessageBox.Show("Xác nhận xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await client.DeleteAsync($"products/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Không thể xóa sản phẩm!"));
                    return;
                }
                await LoadProductsAsync();
                ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message); }
        }

        private async Task SendAsync(Func<HttpClient, Task<HttpResponseMessage>> send, string successMessage)
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var response = await send(client);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ExtractErrorMessageAsync(response, "Không thể lưu sản phẩm!"));
                    return;
                }
                MessageBox.Show(successMessage);
                await LoadProductsAsync();
                ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lưu sản phẩm: " + ex.Message); }
        }

        private void ClearFields()
        {
            _id.Clear(); _barcode.Clear(); _name.Clear(); _price.Value = 0; _stock.Value = 0;
            if (_category.Items.Count > 0) _category.SelectedIndex = 0;
        }

        private sealed class CategoryLookupDto
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
        }

        private sealed class ProductRowDto
        {
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int StockQuantity { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
        }
    }
}
