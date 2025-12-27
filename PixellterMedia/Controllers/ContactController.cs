using Microsoft.AspNetCore.Mvc;

namespace PixellterMedia.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
