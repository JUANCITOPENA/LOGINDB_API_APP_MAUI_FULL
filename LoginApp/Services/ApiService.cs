using System.Net.Http.Json;
using LoginApp.Models;
using System.Text.Json;

namespace LoginApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        public static string BaseUrl { get; set; } = "http://localhost:5000/api/";

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true // Esto hace que ignore si es Mayúscula o Minúscula
        };

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<LoginResponse?> LoginAsync(string usuario, string clave)
        {
            try
            {
                var loginData = new LoginInput { Usuario = usuario.Trim(), Clave = clave.Trim() };
                
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    // Usamos las opciones de ignorar mayúsculas/minúsculas para mayor seguridad
                    return await response.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR CONEXIÓN: {ex.Message}");
            }
            return null;
        }

        public async Task<List<UsuarioDetalle>> GetUsuariosAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<UsuarioDetalle>>($"{BaseUrl}usuarios", _jsonOptions) ?? new();
            }
            catch { return new(); }
        }
    }
}
