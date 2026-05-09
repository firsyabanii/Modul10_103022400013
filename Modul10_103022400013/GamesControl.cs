using Microsoft.AspNetCore.Mvc;

namespace Modul10_103022400013
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesControl : ControllerBase
    {
        private static List<Game> games = new List<Game>
        {
            new Game { Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS", Rating = 8.5, Platform = "PC", Mode = "Multiplayer", IsOnline = true, Harga = 0 },
            new Game { Nama = "GTA V", Developer = "Rockstar Games", TahunRilis = 2013, Genre = "Open World", Rating = 9.5, Platform = "PC, PS 4, PS 5, Xbox", Mode = "Single Player, Multiplayer", IsOnline = true, Harga = 300000 },
            new Game { Nama = "The Witcher 3", Developer = "CD Projekt Red", TahunRilis = 2015, Genre = "RPG", Rating = 9.7, Platform = "PC, PS 4, PS 5, Xbox, Switch", Mode = "Singleplayer", IsOnline = false, Harga = 250000 }
        };

        [HttpGet]
        public ActionResult<List<Game>> GetAll()
        {
            return games;
        }

        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id)
        {
            if (id < 0 || id >= games.Count)
                return NotFound();
            return games[id];
        }

        [HttpPost]
        public ActionResult Post([FromBody] Game game)
        {
            games.Add(game);
            return Ok(games);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteById(int id)
        {
            if (id < 0 || id >= games.Count)
                return NotFound();
            games.RemoveAt(id);
            return Ok(games);  
        }
    }
}
