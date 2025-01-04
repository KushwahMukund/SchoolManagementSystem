using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementSystem2.Controllers
{
    public class MessageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
