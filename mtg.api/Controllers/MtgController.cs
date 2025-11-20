using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using mtg.api.Model;
using mtg.api.Services;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

namespace mtg.api.Controllers
{
    [ApiController]
    [Route("v1/")]
    public class CardsController : ControllerBase
    {
        private readonly HttpClient _http;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public CardsController(IHttpClientFactory httpClientFactory, IWebHostEnvironment env, IConfiguration config)
        {
            _http = httpClientFactory.CreateClient("scryfall");
            _env = env;
            _config = config;
        }

        [HttpGet("cards/{cardName}/{latesd}")]
        public async Task<IActionResult> GetCardByName(string cardName, [FromQuery]string? folder, bool latesd)
        {
            try
            {
                DownloadImages _downloadImages = new DownloadImages();
                var apiUrl = $@"https://api.scryfall.com/cards/search?q=unique:prints%20!""{cardName}""";

                return Ok(await _downloadImages.DownloadSaveImages(_http, _env, _config, apiUrl, cardName, folder, latesd));
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message + ex.StackTrace);
            }

        }

        [HttpPost("decks/{deckName}/{latesd}")]
        public async Task<IActionResult> GetDeck(string deckName, [FromBody] Decks model, bool latesd)
        {
            try
            {
                DownloadImages _downloadImages = new DownloadImages();

                List<string> teste = new List<string>();
                teste = model.CardsNames;
                foreach (var cardName in teste)
                {
                    var apiUrl = $@"https://api.scryfall.com/cards/search?q=unique:prints%20!""{cardName}""";
                    await _downloadImages.DownloadSaveImages(_http, _env, _config, apiUrl, cardName, deckName, latesd);
                }


                return Ok();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message + ex.StackTrace);
            }
        }
    }

}
