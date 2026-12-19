using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    // Quản lý phiên đăng nhập
    public static class SessionManager
    {
        public static string JwtToken { get; set; }
            = string.Empty;

        public static string CurrentRole { get; set; }
            = string.Empty;

        public static string CurrentUsername { get; set; }
            = string.Empty;

        public static string CurrentFullName { get; set; }
            = string.Empty;

        // Kiểm tra đã đăng nhập chưa
        public static bool IsLoggedIn =>
            !string.IsNullOrWhiteSpace(JwtToken);

        // Xóa phiên đăng nhập
        public static void ClearSession()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
        }
    }

    // Dịch vụ gọi Web API
    public static class ApiClientService
    {
        private const string BaseUrl =
            "https://localhost:7123/api/";

        private static readonly HttpClient _client =
            new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            };

        // Đăng nhập lấy JWT Token
        public static async Task<bool> LoginAsync(
            string username, string password)
        {
            SessionManager.ClearSession();

            var loginData = new
            {
                Username = username,
                Password = password
            };

            using var response = await _client
                .PostAsJsonAsync("auth/login", loginData);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return false;

            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content
                .ReadAsStringAsync();

            using var doc = JsonDocument.Parse(jsonString);

            SessionManager.JwtToken = doc.RootElement
                .GetProperty("token").GetString()
                ?? string.Empty;

            SessionManager.CurrentRole = doc.RootElement
                .GetProperty("role").GetString()
                ?? string.Empty;
            SessionManager.CurrentUsername = doc.RootElement
                .GetProperty("username").GetString()
                ?? string.Empty;
            SessionManager.CurrentFullName = doc.RootElement
                .GetProperty("fullName").GetString()
                ?? string.Empty;

            return SessionManager.IsLoggedIn;
        }

        // Tạo HttpClient có Bearer Token
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            };

            if (SessionManager.IsLoggedIn)
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SessionManager.JwtToken);
            }

            return client;
        }

        // Đọc thông báo lỗi chi tiết từ phản hồi API (nếu có)
        public static async Task<string> ExtractErrorMessageAsync(
            HttpResponseMessage response,
            string fallbackMessage)
        {
            try
            {
                string body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body))
                    return fallbackMessage;

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                if (root.TryGetProperty("message", out var msgProp)
                    && msgProp.ValueKind == JsonValueKind.String)
                {
                    return msgProp.GetString() ?? fallbackMessage;
                }

                if (root.TryGetProperty("errors", out var errorsProp)
                    && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    var messages = new StringBuilder();
                    foreach (var field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var err in field.Value.EnumerateArray())
                            {
                                string? text = err.GetString();
                                if (!string.IsNullOrWhiteSpace(text))
                                    messages.AppendLine(text);
                            }
                        }
                    }

                    string result = messages.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(result))
                        return result;
                }

                if (root.TryGetProperty("title", out var titleProp)
                    && titleProp.ValueKind == JsonValueKind.String)
                {
                    return titleProp.GetString() ?? fallbackMessage;
                }
            }
            catch
            {
                // Giữ nguyên thông báo mặc định nếu response không phải JSON hợp lệ
            }

            return fallbackMessage;
        }

        // Lấy dữ liệu bằng Token
        public static async Task<string> GetDataWithTokenAsync(
            string endpoint)
        {
            using var client = CreateAuthenticatedClient();

            using var response = await client.GetAsync(endpoint);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception(
                    "Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception(
                    "Bạn không có quyền thực hiện chức năng này!");
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
