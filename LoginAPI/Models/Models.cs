namespace LoginAPI.Models
{
    public class Rol { public int RolId { get; set; } public string NombreRol { get; set; } = string.Empty; }
    
    public class Usuario {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public int RolId { get; set; }
    }

    public class UsuarioDetalle
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;
    }

    // Modelo ultra simple para el login
    public class LoginRequest 
    { 
        public string Usuario { get; set; } = string.Empty; 
        public string Clave { get; set; } = string.Empty; 
    }
}
