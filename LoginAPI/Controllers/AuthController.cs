using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LoginAPI.Models;
using System.Data;

namespace LoginAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _connectionString;

        public AuthController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // LOG DE DEPURACIÓN: Veremos esto en la terminal negra de la API
            Console.WriteLine($" Intentando Login para: [{request.Usuario}] con clave: [{request.Clave}]");

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    // Volvemos a consulta directa por un momento para asegurar que no sea error del Stored Procedure
                    string sql = @"SELECT U.NombreUsuario, R.NombreRol 
                                   FROM Usuarios U 
                                   INNER JOIN Roles R ON U.RolId = R.RolId 
                                   WHERE U.NombreUsuario = @user AND U.Clave = @pass";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", request.Usuario.Trim());
                    cmd.Parameters.AddWithValue("@pass", request.Clave.Trim());

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Console.WriteLine(" LOGIN EXITOSO");
                            return Ok(new { 
                                Usuario = reader["NombreUsuario"].ToString(), 
                                Rol = reader["NombreRol"].ToString() 
                            });
                        }
                    }
                }
                Console.WriteLine(" LOGIN FALLIDO: No se encontró el usuario");
                return Unauthorized(new { message = "Usuario o clave incorrectos" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR CRÍTICO: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
