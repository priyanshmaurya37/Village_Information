using Microsoft.AspNetCore.Mvc;
using Village_Information_System.Models;

namespace Village_Information_System.Controllers
{
    public class Admin_LoginController : Controller
    {

        DatabaseConnection connection;
        public Admin_LoginController(DatabaseConnection connection)
        {
            this.connection = connection;
        }


        // Admin login Page Code
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Admin_Login data)
        {
            if (!ModelState.IsValid)
            {
                return View(data);
            }

            var user = connection.Admin_Login
                .FirstOrDefault(x => x.email == data.email);

            if (user != null)
            {
                if (user.password == data.password)
                {
                    HttpContext.Session.SetString("loginsession", data.email);
                    return RedirectToAction("Index", "DeskBoard");
                }
                else
                {
                    TempData["login_msg"] = "Login Failed : Password Incorrect";
                }
            }
            else
            {
                TempData["login_msg"] = "Login Failed : Email Incorrect";
            }

            return RedirectToAction("Index");
        }

        //[HttpPost]
        //public IActionResult Index(Admin_Login data)
        //{
        //    var emaillogin = connection.Admin_Login.FirstOrDefault(x => x.email == data.email);
        //    var passlogin = connection.Admin_Login.FirstOrDefault(x=>x.password == data.password);

        //    if(!ModelState.IsValid)
        //    {
        //        return View(data);
        //    }

        //    if(emaillogin != null)
        //    {
        //        if(emaillogin.password== data.password)
        //        {
        //            HttpContext.Session.SetString("loginsession", data.email);
        //            return RedirectToAction("Index", "DeskBoard");
        //        }
        //        else
        //        {
        //            TempData["login_msg"] = "Login Failed : Password Incorrect";
        //            return RedirectToAction("Index");
        //        }

        //    }
        //    else
        //    {
        //        if(passlogin.email != data.email)
        //        {
        //            TempData["login_msg "] = "Login Failed : Email Incorrect";
        //            return RedirectToAction("Index");
        //        }
        //        else
        //        {
        //            TempData["login_msg"] = "Login Failed : Email & Password Incorrect";
        //            return RedirectToAction("Index");
        //        }
        //    }
        //}

        // Admin login Page Code End
    }
}
