namespace SolucionarioSistemoso.Models
{
    public class TipoContenido
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public ICollection<Material> Materiales { get; set; } = new List<Material>();
    }
}
