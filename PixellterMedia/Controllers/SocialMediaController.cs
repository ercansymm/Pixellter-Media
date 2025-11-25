using Microsoft.AspNetCore.Mvc;

namespace PixellterMedia.Controllers
{
    public class SocialMediaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
