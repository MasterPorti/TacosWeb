namespace TacosWeb.Models
{
    public class Taco
    {
        public Guid Id { get; set; }
        public string Sabor { get; set; } = string.Empty;
        public int NumeroDeTortillas { get; set; }
        public bool TieneQueso { get; set; }
        public DateTime FechaDeCreacion { get; set; }
    }
}
