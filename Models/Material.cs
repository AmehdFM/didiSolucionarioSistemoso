using System.ComponentModel.DataAnnotations;

namespace SolucionarioSistemoso.Models
{
    public class Material
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Ingresa un título.")]
        public string Titulo { get; set; } = string.Empty;
        public int TipoContenidoId { get; set; }
        public Dictionary<string,string> Contenido { get; set; } = new Dictionary<string,string>();
        public List<Etiqueta> Etiquetas { get; set; } = new List<Etiqueta>();
        public bool is_suggested { get; set; } 
    }
}
