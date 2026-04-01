using OtpNet;
using Ridesharing.API.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Ridesharing.API.Controllers
{
    public class HomeController : Controller
    {
        public HomeController()
        {
            NotificationSender.initialize();
        }
        public async Task<ActionResult> Index()
        {
           
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}