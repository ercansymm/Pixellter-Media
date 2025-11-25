using Microsoft.AspNetCore.Mvc;

namespace PixellterMedia.Controllers
{
    public class WebSiteSetupController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
