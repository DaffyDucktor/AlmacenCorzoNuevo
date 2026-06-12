namespace AlmacenCorzo.Models
{
    public class Repuesto
    {
        public int Id { get; set; }
        public string CodigoDistro { get; set; } = string.Empty;
        public string CodigoInterno { get; set; } = string.Empty;
        public int IdTipoRepuesto { get; set; }
        public string? Year { get; set; }
        public string Medida { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = "cm";
        public string Cantidad { get; set; } = string.Empty;
        public string Precio { get; set; } = string.Empty;
        public string Variacion { get; set; } = string.Empty;
    }
}
