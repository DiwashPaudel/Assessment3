using System.Text;
using System.Text.Json;
using BiteLaneMobile.Models;

namespace BiteLaneMobile.Services;

public class ApiService
{
    private readonly string _baseUrl;
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    // After login, store the auth cookie so admin API calls work
    private string? _authCookie;

    public bool IsLoggedIn => !string.IsNullOrEmpty(_authCookie);

    public ApiService()
    {
        // Use HTTP (plain) on port 5232 — the web app's HTTP profile.
        // HTTPS is on port 7053 but requires the dev certificate trusted,
        // which causes "Cannot connect" errors in MAUI debug on Windows.
        // Switch to the HTTPS URL + port 7053 only when deploying to production.
#if ANDROID
        _baseUrl = "http://10.0.2.2:5232";   // Android emulator → host loopback
#else
        _baseUrl = "http://localhost:5232";    // Windows / iOS simulator
#endif

        var handler = new HttpClientHandler
        {
            UseCookies = false,          // We manage the cookie manually
            AllowAutoRedirect = false    // Capture Set-Cookie before any redirect
        };

        _http = new HttpClient(handler)
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
        _http.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    // ── AUTH ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// Calls POST /api/auth/login with JSON body.
    /// On success the server also issues the .AspNetCore.Identity.Application cookie
    /// which we capture from Set-Cookie so subsequent admin API calls are authorised.
    /// </summary>
    public async Task<(bool success, string message)> LoginAsync(string email, string password)
    {
        try
        {
            var body = JsonSerializer.Serialize(new { Email = email, Password = password });
            var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("/api/auth/login", content);

            // Capture auth cookie regardless of status code
            if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
            {
                // Join all auth-related cookie fragments
                _authCookie = string.Join("; ",
                    cookies.Select(c => c.Split(';')[0]));
            }

            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<LoginResult>(json, _json);
                if (result?.Success == true)
                {
                    if (result.IsAdmin != true)
                    {
                        _authCookie = null;
                        return (false, "Access denied. Admin account required.");
                    }
                    return (true, $"Welcome, {result.Name ?? email}!");
                }
            }

            // Parse error message from JSON body
            try
            {
                var err = JsonSerializer.Deserialize<LoginResult>(json, _json);
                return (false, err?.Message ?? "Invalid email or password.");
            }
            catch
            {
                return (false, "Invalid email or password.");
            }
        }
        catch (TaskCanceledException)
        {
            return (false, "Connection timed out. Is the web app running?");
        }
        catch (HttpRequestException ex)
        {
            return (false, $"Cannot connect to server.\n{ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"Unexpected error: {ex.Message}");
        }
    }

    private class LoginResult
    {
        public bool Success { get; set; }
        public bool? IsAdmin { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string? Message { get; set; }
    }

    public void Logout() => _authCookie = null;

    // ── HELPERS ───────────────────────────────────────────────────────────────

    private void ApplyAuthCookie()
    {
        _http.DefaultRequestHeaders.Remove("Cookie");
        if (!string.IsNullOrEmpty(_authCookie))
            _http.DefaultRequestHeaders.Add("Cookie", _authCookie);
    }

    // ── PUBLIC API ────────────────────────────────────────────────────────────

    public async Task<List<MenuItemDto>> GetMenuAsync(string? category = null)
    {
        try
        {
            var url = "/api/menu" + (category != null ? $"?category={Uri.EscapeDataString(category)}" : "");
            var json = await _http.GetStringAsync(url);
            return JsonSerializer.Deserialize<List<MenuItemDto>>(json, _json) ?? new();
        }
        catch { return new(); }
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        try
        {
            var json = await _http.GetStringAsync("/api/menu/categories");
            return JsonSerializer.Deserialize<List<string>>(json, _json) ?? new();
        }
        catch { return new(); }
    }

    // ── ADMIN API (requires auth cookie) ─────────────────────────────────────

    /// Returns (orders, errorMessage).
    /// errorMessage is null on success, non-null string on failure.
    public async Task<(List<OrderDto> Orders, string? Error)> GetOrdersAsync(string? status = null)
    {
        ApplyAuthCookie();
        try
        {
            var url = "/api/orders" + (status != null ? $"?status={status}" : "");
            var response = await _http.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _authCookie = null;
                return (new(), "Session expired. Please log out and log in again.");
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                return (new(), "Access denied. Admin role required.");
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Redirect ||
                response.StatusCode == System.Net.HttpStatusCode.Found)
            {
                _authCookie = null;
                return (new(), "Redirected to login — cookie may have expired.");
            }
            if (!response.IsSuccessStatusCode)
            {
                return (new(), $"Server error: HTTP {(int)response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<OrderDto>>(json, _json) ?? new();
            return (orders, null);
        }
        catch (TaskCanceledException)
        {
            return (new(), "Request timed out. Is the web app running on http://localhost:5232?");
        }
        catch (HttpRequestException ex)
        {
            return (new(), $"Connection failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (new(), $"Unexpected error: {ex.Message}");
        }
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
    {
        ApplyAuthCookie();
        try
        {
            var statusInt = status switch
            {
                "Pending"   => 0,
                "Confirmed" => 1,
                "Preparing" => 2,
                "Ready"     => 3,
                "Delivered" => 4,
                "Cancelled" => 5,
                _           => 0
            };
            var body = JsonSerializer.Serialize(new { Status = statusInt });
            var content = new StringContent(body, Encoding.UTF8, "application/json");
            var resp = await _http.PutAsync($"/api/orders/{orderId}/status", content);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
