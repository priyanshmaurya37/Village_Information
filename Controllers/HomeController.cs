using Microsoft.AspNetCore.Mvc;
using Village_Information_System.Models;

namespace Village_Information_System.Controllers
{
    public class HomeController : Controller
    {
        DatabaseConnection con;
        public HomeController(DatabaseConnection con)
        {
            this.con = con;
        }

        // Home page Index data and Group Modaels 
        public IActionResult Index()
        {
            //var data = con.digital_Note.ToList();

            Homegroup hm = new Homegroup
            {
                digital_note = con.digital_Note.ToList(),
                all_people_data = con.all_people_data.ToList(),
                donation_money = con.donation_money.ToList()
            };  
          
            return View(hm);
        }
        public IActionResult People_Village_data()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add_People_Data_Village(all_people_data data)
        {
            con.all_people_data.Add(data);
            con.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Community_United()
        {
            return View();
        }

        public IActionResult Community_United_Data()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Donate_Money_data(donation_money data)
        {
            data.date = DateTime.Now.ToString("dd-MM-yyyy");

            if (data.payment_mode == "Cash")
            {
                data.payment_id = "Cash Payment";
                con.donation_money.Add(data);
                con.SaveChanges();
                return RedirectToAction("Community_United");
            }
            else if (data.payment_mode == "Online Payment")
            {
                return RedirectToAction("Community_United_Data");
            }
            else
            {
                return RedirectToAction("Community_United_Data");
            }
        }
        // Home page Index data and Group Modaels  End

        // This About Page Data
        public IActionResult About()
        {
            return View();
        }
        // This About Page Data

        public IActionResult Panchayat()
        {
            return View();
        }

        public IActionResult Agriculture()
        {
            return View();
        }

        public IActionResult Facilities()
        {
            return View();
        }

        public IActionResult Gallery()
        {
            return View();
        }

        public IActionResult FAQ()
        {
            return View();
        }


        // COntact page Data fill in contact page
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cont_Message(massage_contact data)
        {
            var user = con.massage_contact.FirstOrDefault(x => x.email == data.email);

            if(user != null)
            {
                TempData["alert_msg"] = "<b>Already Registered</b><br><b>You are already part of our village family 😊</b><br>आप पहले से ही हमारे गांव के परिवार का हिस्सा हैं।";
                TempData["alert_type"] = "info";
                return RedirectToAction("Contact");
            }
            else
            {
                con.massage_contact.Add(data);
                con.SaveChanges();
                TempData["alert_msg"] = "<b>Thank You!</b><br><b>Your details have been submitted 😊</b><br>धन्यवाद! आपकी जानकारी सफलतापूर्वक जमा हो गई है।";
                TempData["alert_type"] = "success";
                return RedirectToAction("Contact");
            }
        }
        // COntact page Data fill in contact page

        // Complaints_Village ------------------------------ Strat
        public IActionResult Complaints_Village()
        {
            return View();
        }
        [HttpPost]
        public IActionResult complaint_details_fill(Complaints_note data)
        {
            con.Complaints_note.Add(data);
            con.SaveChanges();
            return RedirectToAction("Index");
        }
        // Complaints_Village ------------------------------ End


        // Our Smart Village Development Model हमारा स्मार्ट गांव विकास मॉडल ------------------ strat

        public IActionResult Information_village()
        {
            return View();
        }

        public IActionResult Smart_Farming()
        {
            return View(); 
        }
        [HttpPost]
        public IActionResult Smart_Forming(Smart_Village_Servies data)
        {
            var samedata = con.Smart_Village_Servies.FirstOrDefault(x => x.Mobile_Public == data.Mobile_Public);
            if(samedata != null)
            {
                TempData["alert"] = "exists";
                return RedirectToAction("Smart_Farming");
            }
            con.Smart_Village_Servies.Add(data);
            con.SaveChanges();
            TempData["alert"] = "success";
            return RedirectToAction("Smart_Farming");
        }

        public IActionResult E_Library()
        {
            return View();
        }
        [HttpPost]
        public IActionResult E_Library(Smart_Village_Servies data)
        {
            var samedata = con.Smart_Village_Servies.FirstOrDefault(x => x.Mobile_Public == data.Mobile_Public);
            if (samedata != null)
            {
                TempData["alert"] = "exists";
                return RedirectToAction("E_Library");
            }
            con.Smart_Village_Servies.Add(data);
            con.SaveChanges();
            TempData["alert"] = "success";
            return RedirectToAction("E_Library");
        }

        public IActionResult Health()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Health(Smart_Village_Servies data)
        {
            var samedata = con.Smart_Village_Servies.FirstOrDefault(x => x.Mobile_Public == data.Mobile_Public );
            if (samedata != null)
            {
                TempData["alert"] = "exists";
                return RedirectToAction("Health");
            }
            con.Smart_Village_Servies.Add(data);
            con.SaveChanges();
            TempData["alert"] = "success";
            return RedirectToAction("Health");
        }

        public IActionResult Green_Energy()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Green_Energy(Smart_Village_Servies data)
        {

            var samedata = con.Smart_Village_Servies.FirstOrDefault(x => x.Mobile_Public == data.Mobile_Public);
            if (samedata != null)
            {
                TempData["alert"] = "exists";
                return RedirectToAction("Green_Energy");
            }
            con.Smart_Village_Servies.Add(data);
            con.SaveChanges();
            TempData["alert"] = "success";
            return RedirectToAction("Green_Energy");
        }
        // Our Smart Village Development Model हमारा स्मार्ट गांव विकास मॉडल ------------------ End

    }
}
