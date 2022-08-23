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
    [Authorize]
    [Authorize(Roles = "Admin")]
    public class WSController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: WS
        public async Task<ActionResult> Index()
        {
            return View(await db.TBL_WS.ToListAsync());
        }

        // GET: WS/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_WS tBL_WS = await db.TBL_WS.FindAsync(id);
            if (tBL_WS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_WS);
        }

        // GET: WS/Create
        public ActionResult Create()
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            return View();
        }

        // POST: WS/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "WS,Quantity,CreateDate,User_ID")] TBL_WS tBL_WS)
        {
            if (ModelState.IsValid)
            {
                tBL_WS.CreateDate = DateTime.Now;
                tBL_WS.User_ID = User.Identity.GetUserId();
                db.TBL_WS.Add(tBL_WS);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(tBL_WS);
        }

        // GET: WS/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_WS tBL_WS = await db.TBL_WS.FindAsync(id);
            if (tBL_WS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_WS);
        }

        // POST: WS/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,WS,Quantity,GazCost,EquationRate,CivilLiability")] TBL_WS tBL_WS)
        {
            if (ModelState.IsValid)
            {
                tBL_WS.CreateDate = DateTime.Now;
                tBL_WS.User_ID = User.Identity.GetUserId();
                db.Entry(tBL_WS).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(tBL_WS);
        }

        // GET: WS/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_WS tBL_WS = await db.TBL_WS.FindAsync(id);
            if (tBL_WS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_WS);
        }

        // POST: WS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_WS tBL_WS = await db.TBL_WS.FindAsync(id);
            db.TBL_WS.Remove(tBL_WS);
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
