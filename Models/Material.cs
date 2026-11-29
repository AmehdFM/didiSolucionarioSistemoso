namespace SolucionarioSistemoso.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int TipoContenidoId { get; set; }
        public Dictionary<string,string> Contenido { get; set; } = new Dictionary<string,string>();
        public TipoContenido TipoContenido { get; set; } = null!;
        public ICollection<Etiqueta> Etiquetas { get; set; } = new List<Etiqueta>();
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
