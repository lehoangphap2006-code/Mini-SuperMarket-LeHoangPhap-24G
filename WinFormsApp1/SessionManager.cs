using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public static async Task<bool> LoginAsync(
            string username, string password)
        {
            var loginData = new { Username = username, Password = password };
            using var response = await _client.PostAsJsonAsync(
                "auth/login", loginData);

            if (!response.IsSuccessStatusCode)
                return false;

            var jsonString = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(jsonString);

            SessionManager.JwtToken = document.RootElement
                .GetProperty("token").GetString() ?? string.Empty;
            SessionManager.CurrentRole = document.RootElement
                .GetProperty("role").GetString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken)
                || string.IsNullOrWhiteSpace(SessionManager.CurrentRole))
            {
                throw new JsonException(
                    "Phản hồi đăng nhập thiếu token hoặc vai trò người dùng.");
            }

            return true;
        }

        public static HttpClient CreateAuthenticatedClient()
        {
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                throw new InvalidOperationException(
                    "Bạn cần đăng nhập trước khi gọi API.");
            }

            var client = new HttpClient
            {
                BaseAddress = _client.BaseAddress
            };
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            return client;
        }

        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateAuthenticatedClient();
            using var response = await client.GetAsync(endpoint);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException(
                    "Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
