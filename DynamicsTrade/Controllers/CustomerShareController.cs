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

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerShareController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: CustomerShare
        public async Task<ActionResult> Index()
        {
            var tBL_CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.OrderByDescending(x=>x.ID).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER).Include(t => t.TBL_TRADEORDER);
            return View(await tBL_CUSTOMERSHARE.ToListAsync());
        }

        // GET: CustomerShare/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE = await db.TBL_CUSTOMERSHARE.FindAsync(id);
            if (tBL_CUSTOMERSHARE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_CUSTOMERSHARE);
        }

        // GET: CustomerShare/Create
        public ActionResult Create(long? id)
        {
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            //ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer");
            ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == id).AsNoTracking().ToList();

            if (id == null)
            {
                ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.OrderBy(x => x.Customer), "ID", "Customer");
                ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER.OrderByDescending(x=>x.ID), "ID", "Data");
            }
            else
            {
                ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x=>x.TBL_CUSTOMERSHARE.Where(c=>c.TradeOrder_ID==id).Count()==0).OrderBy(x=>x.Customer), "ID", "Customer");
                ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER.Where(x => x.ID == id), "ID", "Data");

            }
            return View();
        }

        // POST: CustomerShare/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Customer_ID,TradeOrder_ID,QuantityS,QuantityL,Date,User_ID,CreateDate")] TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE)
        {
            if (ModelState.IsValid)
            {
                if (db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID && x.Customer_ID == tBL_CUSTOMERSHARE.Customer_ID).AsNoTracking().Count() > 0)
                {
                    ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID).AsNoTracking().ToList();
                    ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
                    ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
                    ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
                    ViewBag.Error = "لا يمكن اضافه هذا المتعهد اكثر من مره على نفس امر التوريد .";
                    return View(tBL_CUSTOMERSHARE);
                }
                if((db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().
                    CustomerUsedShareS+ tBL_CUSTOMERSHARE.QuantityS)> db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareS)
                {
                    ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID).AsNoTracking().ToList();
                    ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
                    ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
                    ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
                    ViewBag.Error = "عدد المنزلى اكبر من عدد المنزلى فى امر التوريد  .";
                    return View(tBL_CUSTOMERSHARE);
                }
                if ((db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().
                    CustomerUsedShareL + tBL_CUSTOMERSHARE.QuantityL) > db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareL)
                {
                    ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID).AsNoTracking().ToList();
                    ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
                    ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
                    ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
                    ViewBag.Error = "عدد التجارى اكبر من عدد التجارى فى امر التوريد .";
                    return View(tBL_CUSTOMERSHARE);
                }
                if (db.TBL_CUSTOMER.Find(tBL_CUSTOMERSHARE.Customer_ID).Type_ID==4 && tBL_CUSTOMERSHARE.QuantityL > 0)
                {
                    ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID).AsNoTracking().ToList();
                    ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
                    ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
                    ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
                    ViewBag.Error = "لايمكن إضافه تجارى لشباب الخريجين  .";
                    return View(tBL_CUSTOMERSHARE);
                }
                db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockS += tBL_CUSTOMERSHARE.QuantityS;
                db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockL += tBL_CUSTOMERSHARE.QuantityL;
                db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerUsedShareS += tBL_CUSTOMERSHARE.QuantityS;
                db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerUsedShareL += tBL_CUSTOMERSHARE.QuantityL;
                tBL_CUSTOMERSHARE.User_ID= User.Identity.GetUserId();
                tBL_CUSTOMERSHARE.CreateDate = DateTime.Now;
                tBL_CUSTOMERSHARE.Date = db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().Date;
                db.TBL_CUSTOMERSHARE.Add(tBL_CUSTOMERSHARE);
                await db.SaveChangesAsync();
                return RedirectToAction("Create", new { id = tBL_CUSTOMERSHARE.TradeOrder_ID });
            }
            ViewBag.CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_CUSTOMERSHARE.TradeOrder_ID).AsNoTracking().ToList();
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
            ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
            return View(tBL_CUSTOMERSHARE);
        }

        // GET: CustomerShare/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE = await db.TBL_CUSTOMERSHARE.FindAsync(id);
            if (tBL_CUSTOMERSHARE == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID), "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
            ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER.Where(x=>x.ID==tBL_CUSTOMERSHARE.TradeOrder_ID), "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
            return View(tBL_CUSTOMERSHARE);
        }

        // POST: CustomerShare/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Customer_ID,TradeOrder_ID,QuantityS,QuantityL,Date,User_ID,CreateDate")] TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE)
        {
            if (ModelState.IsValid)
            {
             TBL_CUSTOMERSHARE _CUSTOMERSHARE = db.TBL_CUSTOMERSHARE.Where(x => x.ID == tBL_CUSTOMERSHARE.ID).AsNoTracking().FirstOrDefault();
                if (_CUSTOMERSHARE.QuantityS > tBL_CUSTOMERSHARE.QuantityS)
                {
                    var Q = _CUSTOMERSHARE.QuantityS - tBL_CUSTOMERSHARE.QuantityS;
                    db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockS -= Q;
                    db.TBL_TRADEORDER.Where(x=>x.ID==tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareS -= Q;
                }
                else if (_CUSTOMERSHARE.QuantityS < tBL_CUSTOMERSHARE.QuantityS)
                {
                    var Q = tBL_CUSTOMERSHARE.QuantityS - _CUSTOMERSHARE.QuantityS;
                    db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockS += Q;
                    db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareS += Q;
                }
                if (_CUSTOMERSHARE.QuantityL > tBL_CUSTOMERSHARE.QuantityL)
                {
                    var Q = _CUSTOMERSHARE.QuantityL - tBL_CUSTOMERSHARE.QuantityL;
                    db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockL -= Q;
                    db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareL -= Q;
                }
                else if (_CUSTOMERSHARE.QuantityL < tBL_CUSTOMERSHARE.QuantityL)
                {
                    var Q = tBL_CUSTOMERSHARE.QuantityL - _CUSTOMERSHARE.QuantityL;
                    db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockL += Q;
                    db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerShareL += Q;
                }
                tBL_CUSTOMERSHARE.User_ID = User.Identity.GetUserId();
                tBL_CUSTOMERSHARE.CreateDate = DateTime.Now;
                tBL_CUSTOMERSHARE.Date = db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().Date;
                db.Entry(tBL_CUSTOMERSHARE).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_CUSTOMERSHARE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_CUSTOMERSHARE.Customer_ID);
            ViewBag.TradeOrder_ID = new SelectList(db.TBL_TRADEORDER, "ID", "Data", tBL_CUSTOMERSHARE.TradeOrder_ID);
            return View(tBL_CUSTOMERSHARE);
        }

        //GET: CustomerShare/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE = await db.TBL_CUSTOMERSHARE.FindAsync(id);
            if (tBL_CUSTOMERSHARE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_CUSTOMERSHARE);
        }

        // POST: CustomerShare/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_CUSTOMERSHARE tBL_CUSTOMERSHARE = await db.TBL_CUSTOMERSHARE.FindAsync(id);
            db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockS -= tBL_CUSTOMERSHARE.QuantityS;
            db.TBL_CUSTOMER.Where(x => x.ID == tBL_CUSTOMERSHARE.Customer_ID).FirstOrDefault().StockL -= tBL_CUSTOMERSHARE.QuantityL;
            db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerUsedShareS -= tBL_CUSTOMERSHARE.QuantityS;
            db.TBL_TRADEORDER.Where(x => x.ID == tBL_CUSTOMERSHARE.TradeOrder_ID).FirstOrDefault().CustomerUsedShareL -= tBL_CUSTOMERSHARE.QuantityL;
            db.TBL_CUSTOMERSHARE.Remove(tBL_CUSTOMERSHARE);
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
