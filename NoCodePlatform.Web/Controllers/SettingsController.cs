using Microsoft.AspNetCore.Mvc;

namespace NoCodePlatform.Web.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

