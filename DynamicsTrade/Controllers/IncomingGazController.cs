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

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "User")]
    public class IncomingGazController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: IncomingGaz
        public async Task<ActionResult> Index(string from, string to)
        {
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

            var tBL_INCOMINGGAS = db.TBL_INCOMINGGAS
                .Where(x => DbFunctions.TruncateTime(x.CreateDate) >= fromDateCompare && DbFunctions.TruncateTime(x.CreateDate) <= toDateCompare)
                .OrderByDescending(x => x.ID)
                .Include(t => t.AspNetUser).Include(t => t.TBL_WS);

            return View(await tBL_INCOMINGGAS.ToListAsync());
        }

        public async Task<ActionResult> AllIncoming()
        {
            DateTime date = DateTime.Now.Date;
            var tBL_INCOMINGGAS = db.TBL_INCOMINGGAS.Include(t => t.AspNetUser).Include(t => t.TBL_WS).OrderByDescending(x=>x.ID);//.GroupBy(x=>x.Date);
            return View(await tBL_INCOMINGGAS.ToListAsync());
        }

        // GET: IncomingGaz/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INCOMINGGAS tBL_INCOMINGGAS = await db.TBL_INCOMINGGAS.FindAsync(id);
            if (tBL_INCOMINGGAS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_INCOMINGGAS);
        }

        // GET: IncomingGaz/Create
        public ActionResult Create()
        {
            ViewBag.WS_ID = new SelectList(db.TBL_WS, "ID", "WS");
       //     ViewBag.Name = new SelectList(new []{
       //new { value = "السهام", text = "السهام" },
       //new { value = "بتروجاس", text = "بتروجاس" }
       //     }, "value", "text");
            return View();
        }

        // POST: IncomingGaz/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Name,Date,Quantity,InvoiceNumber,ShipmentNumber,CarNumber,Driver,CreateDate")] TBL_INCOMINGGAS tBL_INCOMINGGAS)
        {
            if (ModelState.IsValid)
            {
                if(db.TBL_WS.AsNoTracking().FirstOrDefault().CivilLiability==0&& db.TBL_WS.AsNoTracking().FirstOrDefault().GazCost == 0)
                {
                    ViewBag.Error = Resources.Resource.AreSorry;
                    ViewBag.Message = "اعداد سعر الغاز";
                    return View("ErrorData");
                }
                db.TBL_TRADEORDER.Where(x=>x.OrderType_ID==1).OrderByDescending(x=>x.ID).FirstOrDefault().FactoryUsedShare += tBL_INCOMINGGAS.Quantity;
                TBL_WS tBL_WS = db.TBL_WS.FirstOrDefault();
                var _WS = tBL_WS.Quantity;
                tBL_WS.Quantity += tBL_INCOMINGGAS.Quantity;
                db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                {
                    Note = " عمليه دخول غاز رقم " + tBL_INCOMINGGAS.ID + " تضاف الى المخازن ",
                    Quantity = tBL_INCOMINGGAS.Quantity ,
                    QBefore = _WS.ToString(),
                    QAfter = tBL_WS.Quantity.ToString(),
                    WS_ID = tBL_WS.ID,
                    TransType = "إضافة",
                    CreateDate = DateTime.Now,
                    Date = tBL_INCOMINGGAS.Date,
                    User_ID = User.Identity.GetUserId(),
                });
                tBL_INCOMINGGAS.Price = db.TBL_WS.AsNoTracking().FirstOrDefault().CivilLiability + db.TBL_WS.AsNoTracking().FirstOrDefault().GazCost;
                tBL_INCOMINGGAS.Total = tBL_INCOMINGGAS.Price * tBL_INCOMINGGAS.Quantity;
                tBL_INCOMINGGAS.WS_ID = db.TBL_WS.AsNoTracking().FirstOrDefault().ID;
                //tBL_INCOMINGGAS.CreateDate = DateTime.Now;
                tBL_INCOMINGGAS.User_ID = User.Identity.GetUserId();
                db.TBL_INCOMINGGAS.Add(tBL_INCOMINGGAS);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.WS_ID = new SelectList(db.TBL_WS, "ID", "WS", tBL_INCOMINGGAS.WS_ID);
            return View(tBL_INCOMINGGAS);
        }

        // GET: IncomingGaz/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {

            //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INCOMINGGAS tBL_INCOMINGGAS = await db.TBL_INCOMINGGAS.FindAsync(id);
            if (tBL_INCOMINGGAS == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_INCOMINGGAS.User_ID);
            ViewBag.WS_ID = new SelectList(db.TBL_WS, "ID", "WS", tBL_INCOMINGGAS.WS_ID);
            return View(tBL_INCOMINGGAS);
        }

        // POST: IncomingGaz/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Name,Date,Quantity,InvoiceNumber,ShipmentNumber,CarNumber,CreateDate,Driver")] TBL_INCOMINGGAS tBL_INCOMINGGAS)
        {
            if (ModelState.IsValid)
            {
                TBL_INCOMINGGAS _INCOMINGGAS =  db.TBL_INCOMINGGAS.Find(tBL_INCOMINGGAS.ID);
                if (_INCOMINGGAS.Quantity != tBL_INCOMINGGAS.Quantity)
                {

                    decimal quantity = tBL_INCOMINGGAS.Quantity - _INCOMINGGAS.Quantity;
                    var _WS = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity;
                    db.TBL_TRADEORDER.Where(x => x.OrderType_ID == 1).OrderByDescending(x => x.ID).FirstOrDefault().FactoryUsedShare += quantity;
                    db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity += quantity;
                    db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                    {
                        Note = " عمليه تعديل غاز رقم " + tBL_INCOMINGGAS.ID + " تعدل فى المخازن ",
                        Quantity = quantity,
                        QBefore = _WS.ToString(),
                        QAfter = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity.ToString(),
                        WS_ID = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().ID,
                        TransType = "تعديل",
                        CreateDate = DateTime.Now,
                        Date = tBL_INCOMINGGAS.Date,
                        User_ID = User.Identity.GetUserId(),
                    });
                    //if (_INCOMINGGAS.Quantity > tBL_INCOMINGGAS.Quantity)
                    //{
                    //    decimal quantity = _INCOMINGGAS.Quantity - tBL_INCOMINGGAS.Quantity;
                    //    db.TBL_TRADEORDER.Where(x => x.OrderType_ID == 1).OrderByDescending(x => x.ID).FirstOrDefault().FactoryUsedShare += quantity;
                    //    db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity += quantity;
                    //}
                    //else if(_INCOMINGGAS.Quantity < tBL_INCOMINGGAS.Quantity)
                    //{
                    //    decimal quantity = _INCOMINGGAS.Quantity - tBL_INCOMINGGAS.Quantity;
                    //    db.TBL_TRADEORDER.Where(x => x.OrderType_ID == 1).OrderByDescending(x => x.ID).FirstOrDefault().FactoryUsedShare += quantity;
                    //    db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity += quantity;
                    //}
                }
                tBL_INCOMINGGAS.Price = db.TBL_WS.AsNoTracking().FirstOrDefault().CivilLiability + db.TBL_WS.AsNoTracking().FirstOrDefault().GazCost;
                tBL_INCOMINGGAS.Total = tBL_INCOMINGGAS.Price * tBL_INCOMINGGAS.Quantity;
                tBL_INCOMINGGAS.WS_ID = db.TBL_WS.AsNoTracking().FirstOrDefault().ID;
                //tBL_INCOMINGGAS.CreateDate = DateTime.Now.Date;
                tBL_INCOMINGGAS.User_ID = User.Identity.GetUserId();
                db.TBL_INCOMINGGAS.AddOrUpdate(tBL_INCOMINGGAS);
                //db.Entry(tBL_INCOMINGGAS).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_INCOMINGGAS.User_ID);
            ViewBag.WS_ID = new SelectList(db.TBL_WS, "ID", "WS", tBL_INCOMINGGAS.WS_ID);
            return View(tBL_INCOMINGGAS);
        }

        // GET: IncomingGaz/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INCOMINGGAS tBL_INCOMINGGAS = await db.TBL_INCOMINGGAS.FindAsync(id);
            if (tBL_INCOMINGGAS == null)
            {
                return HttpNotFound();
            }

            return View(tBL_INCOMINGGAS);
        }

        // POST: IncomingGaz/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_INCOMINGGAS tBL_INCOMINGGAS = await db.TBL_INCOMINGGAS.FindAsync(id);
            var _WS = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity;

            db.TBL_TRADEORDER.Where(x => x.OrderType_ID == 1).OrderByDescending(x => x.ID).FirstOrDefault().FactoryUsedShare -= tBL_INCOMINGGAS.Quantity;
            db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity -= tBL_INCOMINGGAS.Quantity;
            db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
            {
                Note = " عمليه حذف غاز رقم " + tBL_INCOMINGGAS.ID + " تخصم فى المخازن ",
                Quantity = tBL_INCOMINGGAS.Quantity,
                QBefore = _WS.ToString(),
                QAfter = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().Quantity.ToString(),
                WS_ID = db.TBL_WS.Where(x => x.ID == 2).FirstOrDefault().ID,
                TransType = "حذف",
                CreateDate = DateTime.Now,
                Date = tBL_INCOMINGGAS.Date,
                User_ID = User.Identity.GetUserId(),
            });
            
            db.TBL_INCOMINGGAS.Remove(tBL_INCOMINGGAS);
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
