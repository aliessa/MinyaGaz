using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DynamicsTrade.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity.Migrations;
using Microsoft.Reporting.WebForms;
using System.IO;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClosingController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Closing
        public async Task<ActionResult> Index(string from, string to)
        {
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            
            DateTime fromDate;
            DateTime toDate;
            
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                toDate = DateTime.Now;
            }
            else
            {
                fromDate = DateTime.Parse(from);
                toDate = DateTime.Parse(to);
            }
            
            ViewBag.from = fromDate.ToString("yyyy-MM-dd");
            ViewBag.to = toDate.ToString("yyyy-MM-dd");

            var fromDateCompare = fromDate.Date;
            var toDateCompare = toDate.Date;

            var tBL_CLOSING = db.TBL_CLOSING
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromDateCompare && DbFunctions.TruncateTime(x.CreateDate) <= toDateCompare)
                .Include(t => t.AspNetUser)
                .OrderByDescending(x => x.ID);
                
            return View(await tBL_CLOSING.ToListAsync());
        }

        public async Task<ActionResult> Customer(int id)
        {
            var tBL_CUSTOMERCLOSING = db.TBL_CUSTOMERCLOSING.Include(t => t.AspNetUser).Where(x=>x.Closing_ID==id);
            return View(await tBL_CUSTOMERCLOSING.ToListAsync());
        }

        // GET: Closing/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CLOSING tBL_CLOSING = await db.TBL_CLOSING.FindAsync(id);
            if (tBL_CLOSING == null)
            {
                return HttpNotFound();
            }
            return View(tBL_CLOSING);
        }

        // GET: Closing/Create
        public ActionResult Create()
        {

            return View();
        }

        // POST: Closing/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Date")] TBL_CLOSING tBL_CLOSING)
        {
            if (ModelState.IsValid)
            {
                tBL_CLOSING.Date = new DateTime(tBL_CLOSING.Date.Year, tBL_CLOSING.Date.Month, 1);
                tBL_CLOSING.User_ID = User.Identity.GetUserId();
                tBL_CLOSING.CreateDate = DateTime.Now;
                db.TBL_CLOSING.Add(tBL_CLOSING);
                await db.SaveChangesAsync();
                List<TBL_CUSTOMER> customers = db.TBL_CUSTOMER.ToList();
                List<TBL_CUSTOMERCLOSING> _CUSTOMERCLOSING = new List<TBL_CUSTOMERCLOSING>();
                foreach (TBL_CUSTOMER tBL_CUSTOMER in customers)
                {
                    _CUSTOMERCLOSING.Add(new TBL_CUSTOMERCLOSING() {
                    Closing_ID=tBL_CLOSING.ID,
                    Date=tBL_CLOSING.Date,
                    Customer_ID=tBL_CUSTOMER.ID,
                    ReminingS = tBL_CUSTOMER.StockS,
                    ReminingL = tBL_CUSTOMER.StockL,
                    User_ID = User.Identity.GetUserId(),
                    CreateDate= DateTime.Now
                    
                    });
                    

                    tBL_CUSTOMER.StockS = 0;
                    tBL_CUSTOMER.StockL = 0;
                    db.TBL_CUSTOMER.AddOrUpdate(tBL_CUSTOMER);
                    

                }
                db.TBL_CUSTOMERCLOSING.AddRange(_CUSTOMERCLOSING);
                await db.SaveChangesAsync();
                
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CLOSING.User_ID);
            return View(tBL_CLOSING);
        }

        public ActionResult Report(int id)
        {
            string type = "pdf";
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "ClosingCustomer.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            List<TBL_CUSTOMERCLOSING> tBL_CUSTOMERCLOSING = db.TBL_CUSTOMERCLOSING.Where(x => x.Closing_ID == id).ToList();
            foreach (TBL_CUSTOMERCLOSING _CUSTOMERCLOSING in tBL_CUSTOMERCLOSING)
            {
                cm.Add(new ReportModel()
                {
                    ID = _CUSTOMERCLOSING.Customer_ID.ToString(),
                    Date = _CUSTOMERCLOSING.Date,
                    Data =_CUSTOMERCLOSING.TBL_CUSTOMER.Customer,
                    Datal = _CUSTOMERCLOSING.TBL_CUSTOMER.regionCity,
                    Datall = _CUSTOMERCLOSING.TBL_CUSTOMER.TaxID,
                    Name = ((_CUSTOMERCLOSING.ReminingS*12.5)+(_CUSTOMERCLOSING.ReminingL*25)).ToString(),
                    Number ="",
                    Numberl="",
                    Numberll = ""

                });
                
            }

      



            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        // GET: Closing/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CLOSING tBL_CLOSING = await db.TBL_CLOSING.FindAsync(id);
            if (tBL_CLOSING == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CLOSING.User_ID);
            return View(tBL_CLOSING);
        }

        // POST: Closing/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Date,CreateDate,User_ID")] TBL_CLOSING tBL_CLOSING)
        {
            if (ModelState.IsValid)
            {
                List<TBL_CUSTOMER> customers = db.TBL_CUSTOMER.ToList();
                List<TBL_CUSTOMERCLOSING> _CUSTOMERCLOSING = db.TBL_CUSTOMERCLOSING.Where(x => x.Closing_ID == tBL_CLOSING.ID).ToList();
                foreach (TBL_CUSTOMER tBL_CUSTOMER in customers)
                {
                    tBL_CUSTOMER.StockS = _CUSTOMERCLOSING.Where(x=>x.Customer_ID==tBL_CUSTOMER.ID).FirstOrDefault().ReminingS;
                    tBL_CUSTOMER.StockL = _CUSTOMERCLOSING.Where(x=>x.Customer_ID==tBL_CUSTOMER.ID).FirstOrDefault().ReminingL;
                    


                    
                    db.TBL_CUSTOMER.AddOrUpdate(tBL_CUSTOMER);


                }

                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CLOSING.User_ID);
            return View(tBL_CLOSING);
        }

        // GET: Closing/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CLOSING tBL_CLOSING = await db.TBL_CLOSING.FindAsync(id);
            if (tBL_CLOSING == null)
            {
                return HttpNotFound();
            }
            return View(tBL_CLOSING);
        }

        // POST: Closing/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_CLOSING tBL_CLOSING = await db.TBL_CLOSING.FindAsync(id);
            db.TBL_CLOSING.Remove(tBL_CLOSING);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
