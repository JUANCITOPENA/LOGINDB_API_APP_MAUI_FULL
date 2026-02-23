using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LoginAPI.Models;

namespace LoginAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly string _connectionString;

        public RolesController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // GET: api/roles (Listar)
        [HttpGet]
        public IActionResult Get()
        {
            var lista = new List<Rol>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Roles", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Rol { 
                            RolId = (int)reader["RolId"], 
                            NombreRol = reader["NombreRol"].ToString()! 
                        });
                    }
                }
            }
            return Ok(lista);
        }

        // POST: api/roles (Crear)
        [HttpPost]
        public IActionResult Post([FromBody] Rol rol)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Roles (NombreRol) VALUES (@nombre)", conn);
                cmd.Parameters.AddWithValue("@nombre", rol.NombreRol);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Rol creado");
        }

        // DELETE: api/roles/5 (Eliminar)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Roles WHERE RolId = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Rol eliminado");
        }
    }
}
