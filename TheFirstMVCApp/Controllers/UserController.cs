using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using TheFirstMVCApp.Models;

namespace TheFirstMVCApp.Controllers
{
    public class UserController : Controller
    {
        private static List<User> Users = new List<User>
        {
            new User {UserID = 1 , Name = "Mohamed Mosetafa" , Email = "Admin@Admin.com" , Password = "111" , ConfirmPassword= "111" , Role = "Admin"},
            new User {UserID = 2 , Name = "John" , Email = "John@john.com" , Password = "222" , ConfirmPassword= "222" , Role = "User"}
        };

        
       

        public static  bool IsUserExist(int UserID)
        {
            foreach (var U in Users)
            {
                if (U.UserID == UserID)
                    return true;
            }
            return false;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password) {

            foreach (var U in Users)
            {

                if (U.Email == Email && U.Password == Password)
                {
                    HttpContext.Session.SetString("Email", U.Email);
                    HttpContext.Session.SetString("Role", U.Role);

                        return RedirectToAction("index" , "Home");
                }
                   
            }
         
            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User NewUser)
        {

            if (!ModelState.IsValid)
                return View(NewUser);

            bool Exists = Users.Any(u => u.Email == NewUser.Email);

            if (Exists)
            {
                ViewBag.Error = "Email already exists";
                return View(NewUser);
            }

            NewUser.UserID = Users.Count > 0
                             ? Users.Max(u => u.UserID) + 1
                             : 1;

            NewUser.Role = "User";

            Users.Add(NewUser);
            HttpContext.Session.SetString("Email",NewUser.Email);
            HttpContext.Session.SetString("Role",NewUser.Role);


            return RedirectToAction("index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "User");
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
