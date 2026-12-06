using SolucionarioSistemoso.Models;
using Dapper;
using Npgsql;

namespace SolucionarioSistemoso.Services
{
    public class AuthService
    {
        private readonly string _connectionString = "Host=86.48.30.231;Port=5434;Database=produccion;Username=megmin;Password=HiPnpGC0jiPjGzkzQgEu";

        private string sql_iniciar_sesion ="select * from usuario where correo = @correo and contrasena = @contrasena;";

        public Usuario? IniciarSesion(string correo, string contrasena)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var usuario = connection.QueryFirstOrDefault<Usuario>(sql_iniciar_sesion, new { correo, contrasena });
                return usuario;
            }
        }
    }
}
