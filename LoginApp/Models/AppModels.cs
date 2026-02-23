using System.Text.Json.Serialization;

namespace LoginApp.Models 
{
    public class LoginResponse 
    { 
        [JsonPropertyName("usuario")]
        public string Usuario { get; set; } = string.Empty; 

        [JsonPropertyName("rol")]
        public string Rol { get; set; } = string.Empty; 
    }
    
    public class LoginInput 
    { 
        [JsonPropertyName("usuario")]
        public string Usuario { get; set; } = string.Empty; 

        [JsonPropertyName("clave")]
        public string Clave { get; set; } = string.Empty; 
    }

    public class UsuarioDetalle
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombreUsuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [JsonPropertyName("nombreRol")]
        public string NombreRol { get; set; } = string.Empty;
    }
}
