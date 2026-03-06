using XavierAlcerro_20221930056.Models;
using XavierAlcerro_20221930056.Services.Domain;

namespace XavierAlcerro_20221930056.Services.Application
{
    public interface IVideojuegoService
    {
        List<Videojuego> GetAll();
        Videojuego? GetById(int id);
        bool Add(Videojuego videojuego);
        bool Update(int id, Videojuego videojuego);
        bool Delete(int id);
    }

    public class VideojuegoService : IVideojuegoService
    {
        private readonly List<Videojuego> _videojuegos;
        private readonly IVideojuegoValidationService _validationService;
        private int _nextId;

        public VideojuegoService(IVideojuegoValidationService validationService)
        {
            _validationService = validationService;
            _videojuegos = new List<Videojuego>();
            _nextId = 51;
            InitializeData();
        }

        private void InitializeData()
        {
            _videojuegos.AddRange(new[]
            {
                new Videojuego { Id = 1, Titulo = "The Legend of Zelda: Breath of the Wild", Genero = "Aventura", Plataforma = "Nintendo Switch", AnioLanzamiento = 2017, Precio = 59.99, Desarrollador = "Nintendo", Calificacion = 9.8 },
                new Videojuego { Id = 2, Titulo = "Red Dead Redemption 2", Genero = "Acción", Plataforma = "PS4", AnioLanzamiento = 2018, Precio = 49.99, Desarrollador = "Rockstar Games", Calificacion = 9.7 },
                new Videojuego { Id = 3, Titulo = "God of War", Genero = "Acción", Plataforma = "PS4", AnioLanzamiento = 2018, Precio = 39.99, Desarrollador = "Santa Monica Studio", Calificacion = 9.6 },
                new Videojuego { Id = 4, Titulo = "The Witcher 3: Wild Hunt", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2015, Precio = 29.99, Desarrollador = "CD Projekt Red", Calificacion = 9.5 },
                new Videojuego { Id = 5, Titulo = "Super Mario Odyssey", Genero = "Plataformas", Plataforma = "Nintendo Switch", AnioLanzamiento = 2017, Precio = 59.99, Desarrollador = "Nintendo", Calificacion = 9.4 },
                new Videojuego { Id = 6, Titulo = "Grand Theft Auto V", Genero = "Acción", Plataforma = "Multiplataforma", AnioLanzamiento = 2013, Precio = 39.99, Desarrollador = "Rockstar Games", Calificacion = 9.3 },
                new Videojuego { Id = 7, Titulo = "Persona 5 Royal", Genero = "RPG", Plataforma = "PS4", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Atlus", Calificacion = 9.2 },
                new Videojuego { Id = 8, Titulo = "Elden Ring", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2022, Precio = 69.99, Desarrollador = "FromSoftware", Calificacion = 9.1 },
                new Videojuego { Id = 9, Titulo = "Minecraft", Genero = "Sandbox", Plataforma = "Multiplataforma", AnioLanzamiento = 2011, Precio = 29.99, Desarrollador = "Mojang", Calificacion = 9.0 },
                new Videojuego { Id = 10, Titulo = "The Last of Us Part II", Genero = "Acción", Plataforma = "PS4", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Naughty Dog", Calificacion = 8.9 },
                new Videojuego { Id = 11, Titulo = "Hades", Genero = "Roguelike", Plataforma = "Multiplataforma", AnioLanzamiento = 2020, Precio = 24.99, Desarrollador = "Supergiant Games", Calificacion = 8.9 },
                new Videojuego { Id = 12, Titulo = "God of War Ragnarok", Genero = "Acción", Plataforma = "PS5", AnioLanzamiento = 2022, Precio = 69.99, Desarrollador = "Santa Monica Studio", Calificacion = 8.8 },
                new Videojuego { Id = 13, Titulo = "Cyberpunk 2077", Genero = "RPG", Plataforma = "PC", AnioLanzamiento = 2020, Precio = 39.99, Desarrollador = "CD Projekt Red", Calificacion = 7.5 },
                new Videojuego { Id = 14, Titulo = "Hollow Knight", Genero = "Metroidvania", Plataforma = "Multiplataforma", AnioLanzamiento = 2017, Precio = 14.99, Desarrollador = "Team Cherry", Calificacion = 9.0 },
                new Videojuego { Id = 15, Titulo = "Doom Eternal", Genero = "FPS", Plataforma = "Multiplataforma", AnioLanzamiento = 2020, Precio = 39.99, Desarrollador = "id Software", Calificacion = 8.7 },
                new Videojuego { Id = 16, Titulo = "Resident Evil 4 Remake", Genero = "Survival Horror", Plataforma = "Multiplataforma", AnioLanzamiento = 2023, Precio = 69.99, Desarrollador = "Capcom", Calificacion = 8.9 },
                new Videojuego { Id = 17, Titulo = "Final Fantasy VII Remake", Genero = "RPG", Plataforma = "PS4", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Square Enix", Calificacion = 8.8 },
                new Videojuego { Id = 18, Titulo = "Stardew Valley", Genero = "Simulación", Plataforma = "Multiplataforma", AnioLanzamiento = 2016, Precio = 14.99, Desarrollador = "ConcernedApe", Calificacion = 9.2 },
                new Videojuego { Id = 19, Titulo = "Call of Duty: Modern Warfare II", Genero = "FPS", Plataforma = "Multiplataforma", AnioLanzamiento = 2022, Precio = 69.99, Desarrollador = "Infinity Ward", Calificacion = 8.0 },
                new Videojuego { Id = 20, Titulo = "FIFA 24", Genero = "Deportes", Plataforma = "Multiplataforma", AnioLanzamiento = 2023, Precio = 69.99, Desarrollador = "EA Sports", Calificacion = 7.8 },
                new Videojuego { Id = 21, Titulo = "Assassin's Creed Valhalla", Genero = "Acción", Plataforma = "Multiplataforma", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Ubisoft", Calificacion = 8.2 },
                new Videojuego { Id = 22, Titulo = "Spider-Man: Miles Morales", Genero = "Acción", Plataforma = "PS5", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Insomniac Games", Calificacion = 8.7 },
                new Videojuego { Id = 23, Titulo = "Animal Crossing: New Horizons", Genero = "Simulación", Plataforma = "Nintendo Switch", AnioLanzamiento = 2020, Precio = 59.99, Desarrollador = "Nintendo", Calificacion = 8.5 },
                new Videojuego { Id = 24, Titulo = "Sekiro: Shadows Die Twice", Genero = "Acción", Plataforma = "Multiplataforma", AnioLanzamiento = 2019, Precio = 59.99, Desarrollador = "FromSoftware", Calificacion = 9.1 },
                new Videojuego { Id = 25, Titulo = "Genshin Impact", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2020, Precio = 0, Desarrollador = "miHoYo", Calificacion = 8.3 },
                new Videojuego { Id = 26, Titulo = "Horizon Forbidden West", Genero = "Acción", Plataforma = "PS5", AnioLanzamiento = 2022, Precio = 69.99, Desarrollador = "Guerrilla Games", Calificacion = 8.6 },
                new Videojuego { Id = 27, Titulo = "Ghost of Tsushima", Genero = "Acción", Plataforma = "PS4", AnioLanzamiento = 2020, Precio = 49.99, Desarrollador = "Sucker Punch", Calificacion = 9.0 },
                new Videojuego { Id = 28, Titulo = "Celeste", Genero = "Plataformas", Plataforma = "Multiplataforma", AnioLanzamiento = 2018, Precio = 19.99, Desarrollador = "Maddy Makes Games", Calificacion = 9.2 },
                new Videojuego { Id = 29, Titulo = "Death Stranding", Genero = "Aventura", Plataforma = "PC", AnioLanzamiento = 2019, Precio = 39.99, Desarrollador = "Kojima Productions", Calificacion = 8.4 },
                new Videojuego { Id = 30, Titulo = "Baldur's Gate 3", Genero = "RPG", Plataforma = "PC", AnioLanzamiento = 2023, Precio = 59.99, Desarrollador = "Larian Studios", Calificacion = 9.5 },
                new Videojuego { Id = 31, Titulo = "League of Legends", Genero = "MOBA", Plataforma = "PC", AnioLanzamiento = 2009, Precio = 0, Desarrollador = "Riot Games", Calificacion = 8.1 },
                new Videojuego { Id = 32, Titulo = "Valorant", Genero = "FPS", Plataforma = "PC", AnioLanzamiento = 2020, Precio = 0, Desarrollador = "Riot Games", Calificacion = 8.2 },
                new Videojuego { Id = 33, Titulo = "Fortnite", Genero = "Battle Royale", Plataforma = "Multiplataforma", AnioLanzamiento = 2017, Precio = 0, Desarrollador = "Epic Games", Calificacion = 7.9 },
                new Videojuego { Id = 34, Titulo = "Apex Legends", Genero = "Battle Royale", Plataforma = "Multiplataforma", AnioLanzamiento = 2019, Precio = 0, Desarrollador = "Respawn Entertainment", Calificacion = 8.4 },
                new Videojuego { Id = 35, Titulo = "Overwatch 2", Genero = "FPS", Plataforma = "Multiplataforma", AnioLanzamiento = 2022, Precio = 0, Desarrollador = "Blizzard", Calificacion = 7.5 },
                new Videojuego { Id = 36, Titulo = "World of Warcraft", Genero = "MMORPG", Plataforma = "PC", AnioLanzamiento = 2004, Precio = 14.99, Desarrollador = "Blizzard", Calificacion = 8.7 },
                new Videojuego { Id = 37, Titulo = "Diablo IV", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2023, Precio = 69.99, Desarrollador = "Blizzard", Calificacion = 8.3 },
                new Videojuego { Id = 38, Titulo = "Starfield", Genero = "RPG", Plataforma = "Xbox Series X", AnioLanzamiento = 2023, Precio = 69.99, Desarrollador = "Bethesda", Calificacion = 8.1 },
                new Videojuego { Id = 39, Titulo = "Fallout 4", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2015, Precio = 29.99, Desarrollador = "Bethesda", Calificacion = 8.5 },
                new Videojuego { Id = 40, Titulo = "Skyrim", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2011, Precio = 39.99, Desarrollador = "Bethesda", Calificacion = 9.3 },
                new Videojuego { Id = 41, Titulo = "Dark Souls III", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2016, Precio = 39.99, Desarrollador = "FromSoftware", Calificacion = 9.0 },
                new Videojuego { Id = 42, Titulo = "Bloodborne", Genero = "RPG", Plataforma = "PS4", AnioLanzamiento = 2015, Precio = 19.99, Desarrollador = "FromSoftware", Calificacion = 9.2 },
                new Videojuego { Id = 43, Titulo = "Nier: Automata", Genero = "RPG", Plataforma = "Multiplataforma", AnioLanzamiento = 2017, Precio = 39.99, Desarrollador = "PlatinumGames", Calificacion = 8.9 },
                new Videojuego { Id = 44, Titulo = "Monster Hunter: World", Genero = "Acción", Plataforma = "Multiplataforma", AnioLanzamiento = 2018, Precio = 29.99, Desarrollador = "Capcom", Calificacion = 8.8 },
                new Videojuego { Id = 45, Titulo = "Street Fighter VI", Genero = "Lucha", Plataforma = "Multiplataforma", AnioLanzamiento = 2023, Precio = 59.99, Desarrollador = "Capcom", Calificacion = 8.7 },
                new Videojuego { Id = 46, Titulo = "Mortal Kombat 11", Genero = "Lucha", Plataforma = "Multiplataforma", AnioLanzamiento = 2019, Precio = 39.99, Desarrollador = "NetherRealm", Calificacion = 8.4 },
                new Videojuego { Id = 47, Titulo = "Tekken 7", Genero = "Lucha", Plataforma = "Multiplataforma", AnioLanzamiento = 2017, Precio = 19.99, Desarrollador = "Bandai Namco", Calificacion = 8.5 },
                new Videojuego { Id = 48, Titulo = "Super Smash Bros Ultimate", Genero = "Lucha", Plataforma = "Nintendo Switch", AnioLanzamiento = 2018, Precio = 59.99, Desarrollador = "Nintendo", Calificacion = 9.3 },
                new Videojuego { Id = 49, Titulo = "Mario Kart 8 Deluxe", Genero = "Carreras", Plataforma = "Nintendo Switch", AnioLanzamiento = 2017, Precio = 59.99, Desarrollador = "Nintendo", Calificacion = 9.1 },
                new Videojuego { Id = 50, Titulo = "Forza Horizon 5", Genero = "Carreras", Plataforma = "Xbox Series X", AnioLanzamiento = 2021, Precio = 59.99, Desarrollador = "Playground Games", Calificacion = 9.0 }
            });
        }

        public List<Videojuego> GetAll()
        {
            return _videojuegos;
        }

        public Videojuego? GetById(int id)
        {
            return _videojuegos.FirstOrDefault(v => v.Id == id);
        }

        public bool Add(Videojuego videojuego)
        {
            if (!_validationService.ValidateVideojuego(videojuego))
                return false;

            videojuego.Id = _nextId++;
            _videojuegos.Add(videojuego);
            return true;
        }

        public bool Update(int id, Videojuego videojuego)
        {
            var existingVideojuego = _videojuegos.FirstOrDefault(v => v.Id == id);
            if (existingVideojuego == null)
                return false;

            if (!_validationService.ValidateVideojuego(videojuego))
                return false;

            existingVideojuego.Titulo = videojuego.Titulo;
            existingVideojuego.Genero = videojuego.Genero;
            existingVideojuego.Plataforma = videojuego.Plataforma;
            existingVideojuego.AnioLanzamiento = videojuego.AnioLanzamiento;
            existingVideojuego.Precio = videojuego.Precio;
            existingVideojuego.Desarrollador = videojuego.Desarrollador;
            existingVideojuego.Calificacion = videojuego.Calificacion;

            return true;
        }

        public bool Delete(int id)
        {
            var videojuego = _videojuegos.FirstOrDefault(v => v.Id == id);
            if (videojuego == null)
                return false;

            return _videojuegos.Remove(videojuego);
        }
    }
}