using Microsoft.AspNetCore.Mvc;
using CardGame.Models;
using CardGame.Services;

namespace CardGame.Controllers
{
    [ApiController]
    public class CardGameController : ControllerBase
    {
        private readonly DeckService _deckService;

        public CardGameController(DeckService deckService)
        {
            _deckService = deckService;
        }

        [HttpGet]
        [Route("/drawcard")]
        public IActionResult DrawCard()
        {
            var result = _deckService.DrawCard();
            if (result == null)
            {
                return Ok(new { cardName = "No card left", remaining = 0 });
            }
            return Ok(new
            {
                cardName = result.Value.Item1.ToString(),
                remaining = result.Value.Item2
            });
        }

        [HttpPost]
        [Route("/shuffle")]
        public IActionResult ShuffleDeck()
        {
            _deckService.Shuffle();
            return Ok(new
            {
                success = "true",
                remaining = _deckService.RemainingCards
            });
        }

        [HttpPost]
        [Route("/restart")]
        public IActionResult RestartGame()
        {
            _deckService.Restart();
            return Ok(new
            {
                success = "true",
                remaining = 52
            });
        }

        [HttpGet]
        [Route("/show")]
        public IActionResult ShowDeck()
        {
            return Ok(_deckService.ShowCards());
        }

        public class PutCardRequest
        {
            public int m_suit { get; set; }
            public int m_face { get; set; }
        }

        [HttpPost]
        [Route("/putcard")]
        public IActionResult PutCard([FromBody] PutCardRequest request)
        {
            var (success, count) = _deckService.PutCard(request.m_suit, request.m_face);
            return Ok(new
            {
                success = success ? "true" : "false",
                remaining = count
            });
        }
    }
}