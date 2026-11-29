namespace SolucionarioSistemoso.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public ICollection<Material> Materiales { get; set; } = new List<Material>();
    }
}
