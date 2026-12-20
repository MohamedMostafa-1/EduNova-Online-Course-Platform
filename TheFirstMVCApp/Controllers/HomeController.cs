using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TheFirstMVCApp.Models;

namespace TheFirstMVCApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //if (HttpContext.Session.GetString("Email") == null)
            //    return RedirectToAction("Login", "User");

            return View();
        }

       
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
