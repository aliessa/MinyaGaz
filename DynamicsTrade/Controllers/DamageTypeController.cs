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
    public class DamageTypeController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: DamageType
        public async Task<ActionResult> Index()
        {
            var tBL_DAMAGETYPE = db.TBL_DAMAGETYPE.Include(t => t.AspNetUser);
            return View(await tBL_DAMAGETYPE.ToListAsync());
        }

        // GET: DamageType/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGETYPE tBL_DAMAGETYPE = await db.TBL_DAMAGETYPE.FindAsync(id);
            if (tBL_DAMAGETYPE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_DAMAGETYPE);
        }

        // GET: DamageType/Create
        public ActionResult Create()
        {
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            return View();
        }

        // POST: DamageType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Damage,Price")] TBL_DAMAGETYPE tBL_DAMAGETYPE)
        {
            if (ModelState.IsValid)
            {
                tBL_DAMAGETYPE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGETYPE.CreateDate = DateTime.Now;
                db.TBL_DAMAGETYPE.Add(tBL_DAMAGETYPE);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGETYPE.User_ID);
            return View(tBL_DAMAGETYPE);
        }

        // GET: DamageType/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGETYPE tBL_DAMAGETYPE = await db.TBL_DAMAGETYPE.FindAsync(id);
            if (tBL_DAMAGETYPE == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGETYPE.User_ID);
            return View(tBL_DAMAGETYPE);
        }

        // POST: DamageType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Damage,Price")] TBL_DAMAGETYPE tBL_DAMAGETYPE)
        {
            if (ModelState.IsValid)
            {
                tBL_DAMAGETYPE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGETYPE.CreateDate = DateTime.Now;
                db.Entry(tBL_DAMAGETYPE).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGETYPE.User_ID);
            return View(tBL_DAMAGETYPE);
        }

        // GET: DamageType/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGETYPE tBL_DAMAGETYPE = await db.TBL_DAMAGETYPE.FindAsync(id);
            if (tBL_DAMAGETYPE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_DAMAGETYPE);
        }

        // POST: DamageType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_DAMAGETYPE tBL_DAMAGETYPE = await db.TBL_DAMAGETYPE.FindAsync(id);
            db.TBL_DAMAGETYPE.Remove(tBL_DAMAGETYPE);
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
