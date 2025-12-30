using Microsoft.AspNetCore.Mvc;

namespace EmptyProject_MVC_App.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        //[Route("HomePage")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
