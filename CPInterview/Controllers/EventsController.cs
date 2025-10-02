using Microsoft.AspNetCore.Mvc;
using CPInterview.Models;

namespace CPInterview.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventController _eventController;

        public EventsController(EventController eventController)
        {
            _eventController = eventController;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _eventController.GetEvents();
            if (result is OkObjectResult okResult)
            {
                return View(okResult.Value as IEnumerable<Event>);
            }
            return View(Array.Empty<Event>());
        }
    }
}