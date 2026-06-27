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

        [Authorize(Roles = "User")]
        public ActionResult Index()
        {
            DateTime dateTime = DateTime.Now;   
            var ss = User.Identity.GetUserId();
            ViewBag.Paymentlist = db.TBL_PAYMENT.Where(x=> DbFunctions.TruncateTime(x.CreateDate)==dateTime.Date).OrderByDescending(t=>t.ID).ToList();
            if((ViewBag.Paymentlist as List<TBL_PAYMENT>).Count > 1)
            {
                ViewBag.PaymentTotal = Math.Round(db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateTime.Date).OrderByDescending(t => t.ID).Sum(x => x.Amount),3).ToString();
            }
            else
            {
                ViewBag.PaymentTotal = 0;
            }
            ViewBag.SalesS         = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 1 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesL         = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 2 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesSN         = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesLN         = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMotaahedS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==2&& x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMotaahedL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==2&& x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesButaS     = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==1&& x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesButaL     = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==1&& x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMarkazS   = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==3&& x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMarkazL   = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false &&x.TBL_CUSTOMER.Type_ID==3&& x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SaleskharegS    = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 4 && x.Item_ID == 1 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesKharegL    = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 4 && x.Item_ID == 2 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            if (db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) == DbFunctions.TruncateTime(dateTime)).Count() > 0)
            {
                ViewBag.IncamingGaz = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.Quantity);
            }
            else
            {
                ViewBag.IncamingGaz = 0;
            }
            if (ViewBag.SalesS != null && ViewBag.SalesL != null) 
            { ViewBag.EntagGas = Math.Round(((ViewBag.SalesS) + (ViewBag.SalesL * 2)) / db.TBL_WS.FirstOrDefault().EquationRate, 3); 
            } else if(ViewBag.SalesS != null && ViewBag.SalesL == null)
            {
                ViewBag.EntagGas = Math.Round((ViewBag.SalesS) / db.TBL_WS.FirstOrDefault().EquationRate, 3);
            }
            else if (ViewBag.SalesS == null && ViewBag.SalesL != null)
            {
                ViewBag.EntagGas = Math.Round((ViewBag.SalesL * 2) / db.TBL_WS.FirstOrDefault().EquationRate, 3);
            }
            ViewBag.morningcredit = Math.Round( db.TBL_GazStore.OrderByDescending(x => x.ID).FirstOrDefault().Total.Value,3);
            //ViewBag.morningcredit = Math.Round( db.TBL_GazStore.OrderByDescending(x => x.Date).FirstOrDefault().Total.Value,3);
            ViewBag.WSQuantity    = Math.Round( db.TBL_WS.FirstOrDefault().Quantity,3);
            return View();
        }
        public ActionResult report(string date)
        {
            DateTime dateTime = DateTime.ParseExact(date, "dd/MM/yyyy", null);
            var ss = User.Identity.GetUserId();
            ViewBag.Paymentlist = db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateTime.Date).OrderByDescending(t => t.ID).ToList();
            if ((ViewBag.Paymentlist as List<TBL_PAYMENT>).Count > 1)
            {
                ViewBag.PaymentTotal = Math.Round(db.TBL_PAYMENT.Where(x => DbFunctions.TruncateTime(x.CreateDate) == dateTime.Date).OrderByDescending(t => t.ID).Sum(x => x.Amount), 3).ToString();
            }
            else
            {
                ViewBag.PaymentTotal = 0;
            }
            ViewBag.datehome = dateTime.ToString("dd/MM/yyyy");
            ViewBag.SalesS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 1 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 2 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesSN = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesLN = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMotaahedS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 2 && x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMotaahedL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 2 && x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesButaS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 1 && x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesButaL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 1 && x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesMarkazS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 3 && x.Item_ID == 1 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime    )).Sum(x => x.ActQuantity);
            ViewBag.SalesMarkazL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 3 && x.Item_ID == 2 && DbFunctions.TruncateTime(x.TBL_INVOICES.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SaleskharegS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 4 && x.Item_ID == 1 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            ViewBag.SalesKharegL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.TBL_CUSTOMER.Type_ID == 4 && x.Item_ID == 2 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.ActQuantity);
            if (db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) == DbFunctions.TruncateTime(dateTime)).Count() > 0)
            {
                ViewBag.IncamingGaz = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.CreateDate) == DbFunctions.TruncateTime(dateTime)).Sum(x => x.Quantity);
            }
            else
            {
                ViewBag.IncamingGaz = 0;
            }
            if (ViewBag.SalesS != null && ViewBag.SalesL != null) ViewBag.EntagGas = Math.Round(((ViewBag.SalesS) + (ViewBag.SalesL * 2)) / db.TBL_WS.FirstOrDefault().EquationRate, 4);
            ViewBag.morningcredit = Math.Round(db.TBL_GazStore.Where(x=> DbFunctions.TruncateTime(x.Date)== DbFunctions.TruncateTime(dateTime)).OrderByDescending(x => x.ID).FirstOrDefault().Total.Value, 3);
            //ViewBag.morningcredit = Math.Round( db.TBL_GazStore.OrderByDescending(x => x.Date).FirstOrDefault().Total.Value,3);
            //ViewBag.WSQuantity = Math.Round(db.TBL_WS.FirstOrDefault().Quantity, 3);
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