using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Village_Information_System.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Village_Information_System.Controllers
{
    public class DeskBoardController : Controller
    {
        DatabaseConnection con;
        public DeskBoardController(DatabaseConnection con)
        {
            this.con = con;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if(HttpContext.Session.GetString("loginsession")==null)
            {
                context.Result = RedirectToAction("Index","Home");
            }
        }
        // DeskBoard Index Main Page
        public IActionResult Index()
        {
            return View();
        }
        // DeskBoard Index Main PageEnd

        // All People Villagers Information this page 
        public IActionResult Villagers()
        {
            var data = con.all_people_data.ToList();
            return View(data);
        }
        public IActionResult Village_People_Data(int id)
        {
            var data = con.all_people_data.Find(id);
            con.all_people_data.Remove(data);
            con.SaveChanges();
            return RedirectToAction("Villagers");
        }
        // All People Villagers Information this page 

        public IActionResult Schemes()
        {
            return View();
        }

        // Donation Money Data
        public IActionResult Donation_Data()
        {
            var data = con.donation_money.ToList();
            return View(data);
        }
        public IActionResult Donation_Delete(int id)
        {
            var data = con.donation_money.Find(id);
            con.donation_money.Remove(data);
            con.SaveChanges();
            return RedirectToAction("Donation_Data");
        }
        // Donation Money Data End

        public IActionResult Complaints()
        {
            var data = con.Complaints_note.ToList();
            return View(data);
        }
        public IActionResult Notices()
        {
            return View();
        }


        // village information in add img start
        public IActionResult Gallery_Manager()
        {
            return View();
        }
        // village information in add img End



        // Digial Board data Daily fill notes in
        public IActionResult Dig_No_Board()
        {
            var data = con.digital_Note.ToList();
            return View(data);
        }
        public IActionResult Dig_Add_Data()
        {
            return View();
        }
        [HttpPost]
        public IActionResult digital_board_notes(digital_note data)
        {
            //HttpContext.Session.SetString("user",data.note_heading);
            con.digital_Note.Add(data);
            con.SaveChanges();
            return RedirectToAction("Dig_No_Board");
        }
        public IActionResult delete_Notesdata(int id)
        {
            var data = con.digital_Note.Find(id);
            if (data != null)
            {
                con.digital_Note.Remove(data);
                con.SaveChanges();
            }
            return RedirectToAction("Dig_No_Board");
        }
        // Digial Board data in End

        // Contact Board Data 
        public IActionResult Contact_Board()
        {
            var data = con.massage_contact.ToList();
            return View(data);
        }
        public IActionResult delete_Contect(int id)
        {
            var data = con.massage_contact.Find(id);
            if (data != null)
            {
                con.massage_contact.Remove(data);
                con.SaveChanges();
            }
            return RedirectToAction("Contact_Board");
        }
        // Contact Board Data End

        public IActionResult Village_Servier_Data()
        {
            Smart_Group sm = new Smart_Group
            {
                Smart_Village_Servies = con.Smart_Village_Servies.ToList(),
            };
            return View(sm);
            //var data = con.Smart_Village_Servies.ToList();
            //return View(data);
        }
    }
}
