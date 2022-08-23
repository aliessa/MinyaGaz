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
    public class AccountTypeController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: AccountType
        public async Task<ActionResult> Index()
        {
            var tBL_ACCOUNTTYPE = db.TBL_ACCOUNTTYPE.Include(t => t.AspNetUser);
            return View(await tBL_ACCOUNTTYPE.ToListAsync());
        }
       
        // GET: AccountType/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE = await db.TBL_ACCOUNTTYPE.FindAsync(id);
            if (tBL_ACCOUNTTYPE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ACCOUNTTYPE);
        }

        // GET: AccountType/Create
        public ActionResult Create()
        {
           // ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            return View();
        }

        // POST: AccountType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Type")] TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE)
        {
            if (ModelState.IsValid)
            {
                tBL_ACCOUNTTYPE.CreateDate = DateTime.Now;
                tBL_ACCOUNTTYPE.User_ID = User.Identity.GetUserId();
                db.TBL_ACCOUNTTYPE.Add(tBL_ACCOUNTTYPE);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTTYPE.User_ID);
            return View(tBL_ACCOUNTTYPE);
        }

        // GET: AccountType/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE = await db.TBL_ACCOUNTTYPE.FindAsync(id);
            if (tBL_ACCOUNTTYPE == null)
            {
                return HttpNotFound();
            }
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTTYPE.User_ID);
            return View(tBL_ACCOUNTTYPE);
        }

        // POST: AccountType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Type")] TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE)
        {
            if (ModelState.IsValid)
            {
                tBL_ACCOUNTTYPE.CreateDate = DateTime.Now;
                tBL_ACCOUNTTYPE.User_ID = User.Identity.GetUserId();
                db.Entry(tBL_ACCOUNTTYPE).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTTYPE.User_ID);
            return View(tBL_ACCOUNTTYPE);
        }

        // GET: AccountType/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE = await db.TBL_ACCOUNTTYPE.FindAsync(id);
            if (tBL_ACCOUNTTYPE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ACCOUNTTYPE);
        }

        // POST: AccountType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_ACCOUNTTYPE tBL_ACCOUNTTYPE = await db.TBL_ACCOUNTTYPE.FindAsync(id);
            db.TBL_ACCOUNTTYPE.Remove(tBL_ACCOUNTTYPE);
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
