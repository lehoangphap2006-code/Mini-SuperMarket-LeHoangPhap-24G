using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public sealed class FormQuickReport : Form
    {
        private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short };
        private readonly Label _totalOrders = new() { Text = "—" };
        private readonly Label _totalRevenue = new() { Text = "—" };
        private readonly Label _bestSeller = new() { Text = "—" };

        public FormQuickReport()
        {
            Text = "Báo cáo doanh thu";
            BackColor = Color.FromArgb(244, 245, 247);
            BuildLayout();
            Load += async (_, _) => await LoadReportAsync();
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Top, Height = 250, ColumnCount = 1, RowCount = 2, Padding = new Padding(18) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);
            var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            filter.Controls.Add(new Label { Text = "Ngày báo cáo:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            filter.Controls.Add(_date);
            var run = new Button { Text = "Xem báo cáo", Width = 120, Height = 32 };
            run.Click += async (_, _) => await LoadReportAsync();
            filter.Controls.Add(run);
            root.Controls.Add(filter, 0, 0);
            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            AddCard(cards, 0, "Tổng số hóa đơn", _totalOrders);
            AddCard(cards, 1, "Tổng doanh thu", _totalRevenue);
            AddCard(cards, 2, "Mặt hàng bán chạy nhất", _bestSeller);
            root.Controls.Add(cards, 0, 1);
        }

        private static void AddCard(TableLayoutPanel parent, int column, string title, Label value)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(8), Padding = new Padding(14) };
            var heading = new Label { Text = title, Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(70, 80, 95) };
            value.Dock = DockStyle.Fill;
            value.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            value.ForeColor = Color.FromArgb(35, 100, 170);
            value.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(value);
            card.Controls.Add(heading);
            parent.Controls.Add(card, column, 0);
        }

        private async Task LoadReportAsync()
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                string date = _date.Value.ToString("yyyy-MM-dd");
                var report = await client.GetFromJsonAsync<ReportDto>($"orders/report?date={date}");
                if (report == null) throw new InvalidOperationException("Máy chủ trả về báo cáo rỗng.");
                _totalOrders.Text = report.TotalOrders.ToString("N0");
                _totalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                _bestSeller.Text = report.BestSeller;
            }
            catch (Exception ex) { MessageBox.Show("Không thể tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private sealed class ReportDto
        {
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public string BestSeller { get; set; } = string.Empty;
        }
    }
}
