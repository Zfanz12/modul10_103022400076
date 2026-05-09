using Microsoft.AspNetCore.Mvc;
namespace Modul10_103022400076.Controllers
{
    [Route("api/Game")]
    [ApiController]

    public class GameController : ControllerBase
    {
        private static List<Game> _games = new List<Game>
        {
            new Game { id = 1, Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS", Rating = 8.5, Plattform = new List<String> { "PC" }, Mode = new List<String> { "MultiPlayer" }, isOnline = true, Harga = 0 },
            new Game { id = 2, Nama = "GTA V", Developer = "Rockstar Games", TahunRilis = 2013, Genre = "Open World", Rating = 9.5, Plattform = new List<String> { "PS4", "PS5", "PC", "XBOX" }, Mode = new List<String> { "Single-player", "Multiplayer" }, isOnline = true, Harga = 300000 },
            new Game { id = 3, Nama = "The Witcher 3", Developer = "CD Projekt Red", TahunRilis = 2015, Genre = "Action role-playing", Rating = 9.7, Plattform = new List<String> { "PS4", "PS5", "Xbox", "PC" }, Mode = new List<String> { "Single-player" }, isOnline = false, Harga = 250000 }
        };

        [HttpGet]
        public ActionResult<List<Game>> GetAll() => _games;

        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id) => _games[id];
        
        [HttpPost]
        public ActionResult<List<Game>> Create(Game game)
        {
            _games.Add(game);
            return _games;
        }

        [HttpPut("{id}")]
        public ActionResult<List<Game>> Update(int id, Game updatedGame)
        {
            var game = _games.FirstOrDefault(g => g.id == id);
            if (game == null) return NotFound();
            game.Nama = updatedGame.Nama;
            game.Developer = updatedGame.Developer;
            game.TahunRilis = updatedGame.TahunRilis;
            game.Genre = updatedGame.Genre;
            game.Rating = updatedGame.Rating;
            game.Plattform = updatedGame.Plattform;
            game.Mode = updatedGame.Mode;
            game.isOnline = updatedGame.isOnline;
            game.Harga = updatedGame.Harga;
            return _games;
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Game>> Delete(int id)
        {
            var game = _games.FirstOrDefault(g => g.id == id);
            if (game == null) return NotFound();
            _games.Remove(game);
            return _games;
        }
        }
    }
