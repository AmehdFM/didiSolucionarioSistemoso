using Dapper;
using Npgsql;
using System.Text.Json;

using SolucionarioSistemoso.Models;

namespace SolucionarioSistemoso.Services

{
    public class MaterialService
    {
        private readonly string _connectionString = "Host=86.48.30.231;Port=5434;Database=produccion;Username=megmin;Password=HiPnpGC0jiPjGzkzQgEu";

        private const string sql_materiales = """
            SELECT id, titulo, tipo_contenido_id, contenido::text AS contenido
            FROM material
            ORDER BY id;
            """;

        private const string sql_etiquetas = """
            SELECT id, nombre
            FROM etiqueta
            ORDER BY nombre, id;
            """;

        private const string sql_material = """
            SELECT id, titulo, tipo_contenido_id, contenido::text AS contenido
            FROM material
            WHERE id = @id;
            """;

        public List<Material> GetAllMaterials()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                return connection.Query(sql_materiales)
                    .Select(fila => new Material
                    {
                        Id = (int)fila.id,
                        Titulo = (string)fila.titulo,
                        TipoContenidoId = (int)fila.tipo_contenido_id,
                        Contenido = JsonSerializer.Deserialize<Dictionary<string, string>>(
                            (string)fila.contenido) ?? new Dictionary<string, string>()
                    })
                    .ToList();
            }
        }

        public Material? GetMaterial(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var fila = connection.QueryFirstOrDefault(sql_material, new { id });
                if (fila == null)
                {
                    return null;
                }

                return new Material
                {
                    Id = (int)fila.id,
                    Titulo = (string)fila.titulo,
                    TipoContenidoId = (int)fila.tipo_contenido_id,
                    Contenido = JsonSerializer.Deserialize<Dictionary<string, string>>(
                        (string)fila.contenido) ?? new Dictionary<string, string>()
                };
            }
        }

        public List<Etiqueta> GetAllEtiquetas()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                return connection.Query<Etiqueta>(sql_etiquetas).ToList();
            }
        }

    }
}
