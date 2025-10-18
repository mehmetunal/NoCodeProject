using Microsoft.AspNetCore.Mvc;

namespace NoCodePlatform.Web.Controllers
{
    public class BusinessLogicController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

