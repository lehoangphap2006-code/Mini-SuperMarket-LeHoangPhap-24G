
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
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

        // Kiểm tra đã đăng nhập chưa
        public static bool IsLoggedIn =>
            !string.IsNullOrWhiteSpace(JwtToken);

        // Xóa phiên đăng nhập
        public static void ClearSession()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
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
