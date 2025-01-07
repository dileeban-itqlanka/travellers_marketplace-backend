using Microsoft.AspNetCore.Mvc;

namespace ITQLankaAPI.Controllers
{
    public class PNRController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
