using Microsoft.AspNetCore.Mvc;

namespace qlthucung.Controllers
{
    public class DanhMucController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
