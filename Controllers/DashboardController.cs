using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("LoginId") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}
