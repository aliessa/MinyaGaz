using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DynamicsTrade.Models;
using Microsoft.AspNet.Identity;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        [Authorize(Roles = "Roll")]
        public ActionResult Index()
        {
            DateTime dateTime = DateTime.Now;   
            var ss = User.Identity.GetUserId();
            ViewBag.Paymentlist = db.TBL_PAYMENT.Where(x=> DbFunctions.TruncateTime(x.CreateDate)==dateTime.Date).OrderByDescending(t=>t.ID).ToList();
            if((ViewBag.Paymentlist as List<TBL_PAYMENT>).Count > 1)
            {
                ViewBag.PaymentTotal = db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateTime.Date).OrderByDescending(t => t.ID).Sum(x => x.Amount).ToString();
            }
            else
            {
                ViewBag.PaymentTotal = 0;
            }
            ViewBag.WSQuantity = db.TBL_WS.FirstOrDefault().Quantity;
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