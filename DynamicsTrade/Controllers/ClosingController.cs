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
    public class ClosingController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Closing
        public async Task<ActionResult> Index()
        {
            var tBL_CLOSING = db.TBL_CLOSING.Include(t => t.AspNetUser);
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
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            return View();
        }

        // POST: Closing/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Date,CreateDate,User_ID")] TBL_CLOSING tBL_CLOSING)
        {
            if (ModelState.IsValid)
            {
                tBL_CLOSING.Date = new DateTime(tBL_CLOSING.Date.Year, tBL_CLOSING.Date.Month, 1);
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
                db.Entry(tBL_CLOSING).State = EntityState.Modified;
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
