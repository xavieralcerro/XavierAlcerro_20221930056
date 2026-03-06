using XavierAlcerro_20221930056.Models;

namespace XavierAlcerro_20221930056.Services.Domain
{
    public interface IVideojuegoValidationService
    {
        bool ValidateTitulo(string titulo);
        bool ValidateAnio(int anio);
        bool ValidatePrecio(double precio);
        bool ValidateCalificacion(double calificacion);
        bool ValidateVideojuego(Videojuego videojuego);
    }

    public class VideojuegoValidationService : IVideojuegoValidationService
    {
        public bool ValidateTitulo(string titulo)
        {
            return !string.IsNullOrWhiteSpace(titulo) && titulo.Length >= 2;
        }

        public bool ValidateAnio(int anio)
        {
            int anioActual = DateTime.Now.Year;
            return anio >= 1970 && anio <= anioActual + 1;
        }

        public bool ValidatePrecio(double precio)
        {
            return precio >= 0 && precio <= 999.99;
        }

        public bool ValidateCalificacion(double calificacion)
        {
            return calificacion >= 0 && calificacion <= 10;
        }

        public bool ValidateVideojuego(Videojuego videojuego)
        {
            if (videojuego == null)
                return false;

            return ValidateTitulo(videojuego.Titulo) &&
                   ValidateAnio(videojuego.AnioLanzamiento) &&
                   ValidatePrecio(videojuego.Precio) &&
                   ValidateCalificacion(videojuego.Calificacion) &&
                   !string.IsNullOrWhiteSpace(videojuego.Genero) &&
                   !string.IsNullOrWhiteSpace(videojuego.Plataforma) &&
                   !string.IsNullOrWhiteSpace(videojuego.Desarrollador);
        }
    }
}