using Microsoft.AspNetCore.Mvc;

namespace demo1.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
