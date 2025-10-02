using Microsoft.AspNetCore.Mvc;

namespace CPInterview.Controllers
{
    public class CalendarController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/Calendar/Index.cshtml");
        }
    }
}
