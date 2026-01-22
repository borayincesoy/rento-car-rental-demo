using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rento.Data;
using Rento.Models;

namespace Rento.Controllers
{
    public class HomeController : Controller
    {
        private RentoContext db = new RentoContext();

        // Car_Info Action
        public ActionResult Car_Info(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null)
            {
                return HttpNotFound();
            }
            return View(car);
        }

        public ActionResult Car_List()
        {
            var cars = db.Cars.ToList();

            return View(cars);
        }

        public ActionResult Index()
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