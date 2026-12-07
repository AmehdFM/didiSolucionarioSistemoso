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
    WHERE is_suggested = @isSuggested
    ORDER BY id;
    """;

        private const string sql_etiquetas = """
            SELECT id, nombre
            FROM etiqueta
            ORDER BY nombre, id;
            """;

        /*
        private const string sql_material = """
            SELECT id, titulo, tipo_contenido_id, contenido::text AS contenido
            FROM material
            WHERE id = @id;
            """;
        */
        private const string sql_material = """
    SELECT id, titulo, tipo_contenido_id, contenido::text AS contenido, is_suggested
    FROM material
    WHERE id = @id
      AND (@soloPublicados = FALSE OR is_suggested = FALSE);
    """;

        private const string sql_tipos_contenido = """
            SELECT id, nombre
            FROM tipo_contenido
            ORDER BY nombre, id;
            """;

        private const string sql_crear_material = """
            INSERT INTO material (titulo, tipo_contenido_id, contenido)
            VALUES (@titulo, @tipoContenidoId, CAST(@contenido AS jsonb));
            """;

        //Agrega true a is_suggested para indicar que es una sugerencia
        private const string sql_crear_sugerencia = """
    INSERT INTO material (titulo, tipo_contenido_id, contenido, is_suggested)
    VALUES (@titulo, @tipoContenidoId, CAST(@contenido AS jsonb), TRUE);
    """;

        private const string sql_editar_material = """
            UPDATE material
            SET titulo = @titulo, tipo_contenido_id = @tipoContenidoId,
                contenido = CAST(@contenido AS jsonb)
            WHERE id = @id;
            """;

        private const string sql_eliminar_material = """
            DELETE FROM material
            WHERE id = @id;
            """;

        public List<Material> GetAllMaterials(bool isSuggested)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            //Le da el valor de isSuggested a dapper
            return connection.Query(sql_materiales, new { isSuggested })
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

        //public Material? GetMaterial(int id)
        public Material? GetMaterial(int id, bool soloPublicados = false)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                //var fila = connection.QueryFirstOrDefault(sql_material, new { id });
                var fila = connection.QueryFirstOrDefault(
                sql_material, new { id, soloPublicados });
                if (fila == null)
                {
                    return null;
                }

                return new Material
                {
                    //nuevo
                    is_suggested = (bool)fila.is_suggested,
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

        public List<TipoContenido> GetAllTiposContenido()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                return connection.Query<TipoContenido>(sql_tipos_contenido).ToList();
            }
        }

        public bool GuardarMaterial(Material material)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var sql = material.Id == 0 ? sql_crear_material : sql_editar_material;
                return connection.Execute(sql, new
                {
                    id = material.Id,
                    titulo = material.Titulo,
                    tipoContenidoId = material.TipoContenidoId,
                    contenido = JsonSerializer.Serialize(material.Contenido)
                }) > 0;
            }
        }
        public bool AceptarSugerencia(Material material)
        {
            const string sql = """
        UPDATE material
        SET titulo = @titulo,
            tipo_contenido_id = @tipoContenidoId,
            contenido = CAST(@contenido AS jsonb),
            is_suggested = FALSE
        WHERE id = @id AND is_suggested = TRUE;
        """;

            using var connection = new NpgsqlConnection(_connectionString);

            return connection.Execute(sql, new
            {
                id = material.Id,
                titulo = material.Titulo,
                tipoContenidoId = material.TipoContenidoId,
                contenido = JsonSerializer.Serialize(material.Contenido)
            }) == 1;
        }

        //Nuevo Método para guardar sugerencias, similar a GuardarMaterial pero con is_suggested = true
        public void GuardarSugerencia(
    string titulo,
    int tipoContenidoId,
    Dictionary<string, string> contenido)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            connection.Execute(sql_crear_sugerencia, new
            {
                titulo,
                tipoContenidoId,
                contenido = JsonSerializer.Serialize(contenido)
            });
        }

        public bool EliminarMaterial(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                return connection.Execute(sql_eliminar_material, new { id }) > 0;
            }
        }

    }
}
