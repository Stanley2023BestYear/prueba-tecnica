namespace Prueba_Tecnica.Models
{
    public class Marker
    {
        // Modelo simple de marcador       
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Label { get; set; }
        public string Color { get; set; } = "blue";   
    }
}
