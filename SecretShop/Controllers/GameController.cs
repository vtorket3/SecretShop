using Microsoft.AspNetCore.Mvc;
using SecretShop.Models;
using SecretShop.Services;

namespace SecretShop.Controllers
{
    public class GameController : Controller
    {
        private readonly GameService _gameService;
        private readonly ArtifactGenerator _generator;

        public GameController(
            GameService gameService,
            ArtifactGenerator generator)
        {
            _gameService = gameService;
            _generator = generator;
        }

        public IActionResult Index()
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            return View(state);
        }

     
        [HttpPost]
        public IActionResult NewGame()
        {
            _gameService.Reset(HttpContext.Session);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Inspect(string toolId)
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (state.CurrentCustomer == null || state.IsGameOver)
                return RedirectToAction("Index");

            var validTools = new[] { "magnifier", "uv", "scales", "catalog" };
            if (!validTools.Contains(toolId))
                return BadRequest();

            if (state.InspectionPoints <= 0)
            {
                state.Message = "Очки осмотра закончились.";
            }
            else
            {
                var tag = state.CurrentCustomer.Artifact.Tags
                    .FirstOrDefault(t => !t.IsRevealed && t.RequiredTool == toolId);

                if (tag == null)
                {
                    state.InspectionPoints--;
                    state.Message = "Инструмент ничего нового не выявил. Потрачено 1 очко осмотра.";
                }
                else if (state.InspectionPoints < tag.InspectionCost)
                {
                    state.Message = "Недостаточно очков осмотра для этой экспертизы.";
                }
                else
                {
                    state.InspectionPoints -= tag.InspectionCost;
                    tag.IsRevealed = true;
                    state.Message = "Экспертиза завершена: обнаружено свойство «" + tag.Name + "».";
                }
            }

            _gameService.Save(HttpContext.Session, state);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Offer(int price)
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (state.CurrentCustomer == null || state.IsGameOver)
                return RedirectToAction("Index");

            Customer customer = state.CurrentCustomer;

            if (price <= 0 || price > state.Money)
            {
                state.Message = "Вы не можете предложить такую сумму.";
            }
            else if (price >= customer.MinimumAcceptedPrice)
            {
                state.Money -= price;

                state.Inventory.Add(customer.Artifact);

                CompleteCustomer(state);

                state.Message = customer.Name +
                    " согласился на ваше предложение! Предмет куплен.";
            }
            else
            {
                customer.Patience--;

                if (customer.Patience <= 0)
                {
                    CompleteCustomer(state);

                    state.Message = customer.Name +
                        " рассердился и покинул ломбард.";
                }
                else
                {
                    state.Message = customer.Name +
                        " отказался. Попробуйте предложить больше.";
                }
            }

            _gameService.Save(HttpContext.Session, state);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Refuse()
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (state.CurrentCustomer != null && !state.IsGameOver)
            {
                CompleteCustomer(state);
                state.Message = "Вы отказались от сделки.";
            }

            _gameService.Save(HttpContext.Session, state);

            return RedirectToAction("Index");
        }

        private void CompleteCustomer(GameState state)
        {
            state.CustomersToday++;
            state.CustomersServed++;

            state.CurrentCustomer = null;
        }

        [HttpPost]
        public IActionResult NextCustomer()
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (!state.IsGameOver &&
                state.CurrentCustomer == null &&
                state.CustomersToday < state.CustomersPerDay)
            {
                state.CurrentCustomer = _generator.GenerateCustomer();
                state.Message = "В ломбард вошёл новый посетитель.";
            }

            _gameService.Save(HttpContext.Session, state);

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Sell(Guid artifactId)
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (state.IsGameOver)
                return RedirectToAction("Index");

            Artifact? artifact = state.Inventory
                .FirstOrDefault(x => x.Id == artifactId);

            if (artifact != null)
            {
                int salePrice = _generator.CalculateTruePrice(artifact);

                state.Money += salePrice;

                state.Inventory.Remove(artifact);

                state.Message = "Предмет продан за " +
                    salePrice + " монет.";
            }

            _gameService.Save(HttpContext.Session, state);

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult FinishDay()
        {
            GameState state = _gameService.GetState(HttpContext.Session);

            if (state.IsGameOver || state.CurrentCustomer != null)
                return RedirectToAction("Index");

            if (state.CustomersToday < state.CustomersPerDay)
            {
                state.Message = "Вы ещё не обслужили всех посетителей.";
            }
            else if (state.Money < state.DailyPayment)
            {
                state.IsGameOver = true;
                state.Message = "Вы не смогли оплатить долги. Ваш ломбард закрыт.";
            }
            else
            {
                state.Money -= state.DailyPayment;

                state.Day++;
                state.CustomersToday = 0;
                state.InspectionPoints = 5;

                state.CurrentCustomer = _generator.GenerateCustomer();

                state.Message = "Начался новый рабочий день. Вы оплатили " +
                    state.DailyPayment + " монет.";
            }

            _gameService.Save(HttpContext.Session, state);

            return RedirectToAction("Index");
        }
    }
}