namespace PruebaAppsMoviles_HernandezAngelo.Models
{
    public class Camion
    {
        public int Id { get; set; }
        public int CompaniaId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public double CapacidadToneladas { get; set; }
        public string Conductor { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}
