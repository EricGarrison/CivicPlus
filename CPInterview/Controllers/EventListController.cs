using Microsoft.AspNetCore.Mvc;
using CPInterview.Models;

namespace CPInterview.Controllers
{
    public class EventListController : Controller
    {
        private readonly EventController _eventController;

        public EventListController(EventController eventController)
        {
            _eventController = eventController;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _eventController.GetEvents();
            if (result is OkObjectResult okResult)
            {
                return View("~/Views/Events/Index.cshtml", okResult.Value as IEnumerable<Event>);
            }
            return View("~/Views/Events/Index.cshtml", Array.Empty<Event>());
        }
    }
}