using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LoginAPI.Models;

namespace LoginAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly string _connectionString;

        public UsuariosController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // GET: api/usuarios (Listar usando la VISTA)
        [HttpGet]
        public IActionResult Get()
        {
            var lista = new List<UsuarioDetalle>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Usamos la vista creada en el script SQL
                SqlCommand cmd = new SqlCommand("SELECT * FROM Vista_Usuarios_Roles", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new UsuarioDetalle { 
                            Id = (int)reader["Id"], 
                            NombreUsuario = reader["NombreUsuario"].ToString()!,
                            Clave = reader["Clave"].ToString()!,
                            NombreRol = reader["NombreRol"].ToString()!
                        });
                    }
                }
            }
            return Ok(lista);
        }

        // POST: api/usuarios (Crear)
        [HttpPost]
        public IActionResult Post([FromBody] Usuario user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES (@user, @pass, @rol)", conn);
                cmd.Parameters.AddWithValue("@user", user.NombreUsuario);
                cmd.Parameters.AddWithValue("@pass", user.Clave);
                cmd.Parameters.AddWithValue("@rol", user.RolId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Usuario creado");
        }

        // PUT: api/usuarios/5 (Actualizar)
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Usuario user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET NombreUsuario=@user, Clave=@pass, RolId=@rol WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@user", user.NombreUsuario);
                cmd.Parameters.AddWithValue("@pass", user.Clave);
                cmd.Parameters.AddWithValue("@rol", user.RolId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Usuario actualizado");
        }

        // DELETE: api/usuarios/5 (Eliminar)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Usuarios WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Usuario eliminado");
        }
    }
}
