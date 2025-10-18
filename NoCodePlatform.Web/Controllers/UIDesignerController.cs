using Microsoft.AspNetCore.Mvc;

namespace NoCodePlatform.Web.Controllers
{
    public class UIDesignerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

