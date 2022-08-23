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
    public class ExtraFeesController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: ExtraFees
        public async Task<ActionResult> Index()
        {
            var tBL_EXTRAFEES = db.TBL_EXTRAFEES.Include(t => t.TBL_CUSTOMERTYPE);
            return View(await tBL_EXTRAFEES.ToListAsync());
        }

        // GET: ExtraFees/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXTRAFEES tBL_EXTRAFEES = await db.TBL_EXTRAFEES.FindAsync(id);
            if (tBL_EXTRAFEES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_EXTRAFEES);
        }

        // GET: ExtraFees/Create
        public ActionResult Create()
        {
            ViewBag.CustomerType_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType");
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item");
            return View();
        }

        // POST: ExtraFees/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,ExtraFees,Amount,CustomerType_ID,Item_ID")] TBL_EXTRAFEES tBL_EXTRAFEES)
        {
            if (ModelState.IsValid)
            {
                db.TBL_EXTRAFEES.Add(tBL_EXTRAFEES);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.CustomerType_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_EXTRAFEES.CustomerType_ID);
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_EXTRAFEES.Item_ID);
            return View(tBL_EXTRAFEES);
        }

        // GET: ExtraFees/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXTRAFEES tBL_EXTRAFEES = await db.TBL_EXTRAFEES.FindAsync(id);
            if (tBL_EXTRAFEES == null)
            {
                return HttpNotFound();
            }
            ViewBag.CustomerType_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_EXTRAFEES.CustomerType_ID);
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_EXTRAFEES.Item_ID);
            return View(tBL_EXTRAFEES);
        }

        // POST: ExtraFees/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,ExtraFees,Amount,CustomerType_ID,Item_ID")] TBL_EXTRAFEES tBL_EXTRAFEES)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tBL_EXTRAFEES).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.CustomerType_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_EXTRAFEES.CustomerType_ID);
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_EXTRAFEES.Item_ID);
            return View(tBL_EXTRAFEES);
        }

        // GET: ExtraFees/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXTRAFEES tBL_EXTRAFEES = await db.TBL_EXTRAFEES.FindAsync(id);
            if (tBL_EXTRAFEES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_EXTRAFEES);
        }

        // POST: ExtraFees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_EXTRAFEES tBL_EXTRAFEES = await db.TBL_EXTRAFEES.FindAsync(id);
            db.TBL_EXTRAFEES.Remove(tBL_EXTRAFEES);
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
