using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinigi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Error() => View();
    }
}