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
    public class AccountsController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Accounts
        public async Task<ActionResult> Index()
        {
            var tBL_ACCOUNTS = db.TBL_ACCOUNTS.Include(t => t.AspNetUser).Include(t => t.TBL_ACCOUNTTYPE);
            return View(await tBL_ACCOUNTS.ToListAsync());
        }
        public async Task<ActionResult> AccTrans(int id)
        {
            var tbl_accTrans = db.TBL_ACCOUNTSTRANSACTION.Where(i => i.Account_ID == id).Include(t => t.AspNetUser).Include(t => t.TBL_ACCOUNTS).Include(t => t.TBL_CUSTOMER);
            return View(await tbl_accTrans.ToListAsync());
        }
        // GET: Accounts/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTS tBL_ACCOUNTS = await db.TBL_ACCOUNTS.FindAsync(id);
            if (tBL_ACCOUNTS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ACCOUNTS);
        }

        // GET: Accounts/Create
        public ActionResult Create()
        {
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.AccountType_ID = new SelectList(db.TBL_ACCOUNTTYPE, "ID", "Type");
            return View();
        }

        // POST: Accounts/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Account,Balance,AccountType_ID")] TBL_ACCOUNTS tBL_ACCOUNTS)
        {
            if (ModelState.IsValid)
            {
                tBL_ACCOUNTS.CreateDate = DateTime.Now;
                tBL_ACCOUNTS.User_ID = User.Identity.GetUserId();
                db.TBL_ACCOUNTS.Add(tBL_ACCOUNTS);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTS.User_ID);
            ViewBag.AccountType_ID = new SelectList(db.TBL_ACCOUNTTYPE, "ID", "Type", tBL_ACCOUNTS.AccountType_ID);
            return View(tBL_ACCOUNTS);
        }

        // GET: Accounts/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTS tBL_ACCOUNTS = await db.TBL_ACCOUNTS.FindAsync(id);
            if (tBL_ACCOUNTS == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTS.User_ID);
            ViewBag.AccountType_ID = new SelectList(db.TBL_ACCOUNTTYPE, "ID", "Type", tBL_ACCOUNTS.AccountType_ID);
            return View(tBL_ACCOUNTS);
        }

        // POST: Accounts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Account,Balance,AccountType_ID")] TBL_ACCOUNTS tBL_ACCOUNTS)
        {
            if (ModelState.IsValid)
            {
                tBL_ACCOUNTS.CreateDate = DateTime.Now;
                tBL_ACCOUNTS.User_ID = User.Identity.GetUserId();
                db.Entry(tBL_ACCOUNTS).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_ACCOUNTS.User_ID);
            ViewBag.AccountType_ID = new SelectList(db.TBL_ACCOUNTTYPE, "ID", "Type", tBL_ACCOUNTS.AccountType_ID);
            return View(tBL_ACCOUNTS);
        }

        // GET: Accounts/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_ACCOUNTS tBL_ACCOUNTS = await db.TBL_ACCOUNTS.FindAsync(id);
            if (tBL_ACCOUNTS == null)
            {
                return HttpNotFound();
            }
            return View(tBL_ACCOUNTS);
        }

        // POST: Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_ACCOUNTS tBL_ACCOUNTS = await db.TBL_ACCOUNTS.FindAsync(id);
            db.TBL_ACCOUNTS.Remove(tBL_ACCOUNTS);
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
