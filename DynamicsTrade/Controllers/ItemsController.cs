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

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ItemsController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Items
        public async Task<ActionResult> Index()
        {
            var tBL_ITEMS = db.TBL_ITEMS.Include(t => t.AspNetUser);
            return View(await tBL_ITEMS.ToListAsync());
        }

        // GET: Items/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ITEMS tBL_ITEMS = await db.TBL_ITEMS.FindAsync(id);
            if (tBL_ITEMS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ITEMS);
        }

        // GET: Items/Create
        public ActionResult Create()
        {
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            return View();
        }

        // POST: Items/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Item,Price,ItemCode,CreateDate,User_ID")] TBL_ITEMS tBL_ITEMS)
        {
            if (ModelState.IsValid)
            {
                db.TBL_ITEMS.Add(tBL_ITEMS);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ITEMS.User_ID);
            return View(tBL_ITEMS);
        }

        // GET: Items/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ITEMS tBL_ITEMS = await db.TBL_ITEMS.FindAsync(id);
            if (tBL_ITEMS == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ITEMS.User_ID);
            return View(tBL_ITEMS);
        }

        // POST: Items/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Item,Price,ItemCode,CreateDate,User_ID")] TBL_ITEMS tBL_ITEMS)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tBL_ITEMS).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ITEMS.User_ID);
            return View(tBL_ITEMS);
        }

        // GET: Items/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ITEMS tBL_ITEMS = await db.TBL_ITEMS.FindAsync(id);
            if (tBL_ITEMS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ITEMS);
        }

        // POST: Items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_ITEMS tBL_ITEMS = await db.TBL_ITEMS.FindAsync(id);
            db.TBL_ITEMS.Remove(tBL_ITEMS);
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
