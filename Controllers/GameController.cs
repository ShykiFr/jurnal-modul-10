using Microsoft.AspNetCore.Mvc;

namespace Modul10_103022400090.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        public static string[] platformValo = { "PC" };
        public static string[] platformGTA = { "PC", "PS4", "PS5", "Xbox" };
        public static string[] platformWitcher = { "PC", "PS4", "PS5", "Xbox", "Switch" };
        public static string[] modeValo = { "Multiplayer" };
        public static string[] modeGTA = { "Singleplayer", "Multiplayer" };
        public static string[] modeWicther = { "Singleplayer" };

        public static List<Game> games = new List<Game>()
        {
            new Game(1, "Valorant", "Riot Games", 2020, "FPS", 8.5, platformValo, modeValo, true, 0),
            new Game(2, "GTA V", "Rockstar Games", 2013, "Open World", 9.5, platformGTA, modeGTA, true, 300000),
            new Game(3, "The Witcher 3", "CD Projekt Red", 2015, "RPG", 9.7, platformWitcher, modeWicther, false, 250000)
        };

        [HttpGet]
        public List<Game> Get()
        {
            return games;
        }

        [HttpGet("{id}")]
        public Game GetById(int id)
        {
            return games[id - 1];
        }

        [HttpPost]
        public void Post([FromBody] Game game)
        {
            games.Add(game);
        }

        [HttpPut("{id}")]
        public ActionResult Put([FromBody] Game game, int id)
        {
            var index = games.FindIndex(Game => Game.id == id);
            if (id > games.Count || id < 0)
            {
                return NotFound();
            }
            games[index] = game;
            return Ok(game);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteById(int id) 
        {
            if (id > games.Count || id < 0)
            {
                return NotFound(); 
            }    
            games.RemoveAt(id - 1);
            return NoContent();
        }
    }
}
