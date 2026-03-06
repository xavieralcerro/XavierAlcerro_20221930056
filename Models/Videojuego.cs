namespace XavierAlcerro_20221930056.Models
{
    public class Videojuego
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public int AnioLanzamiento { get; set; }
        public double Precio { get; set; }
        public string Desarrollador { get; set; } = string.Empty;
        public double Calificacion { get; set; }
    }
}