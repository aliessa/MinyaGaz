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
    public class ExpensesController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Expenses
        public async Task<ActionResult> Index()
        {
            var tBL_EXPENSES = db.TBL_EXPENSES.Include(t => t.AspNetUser).Include(t => t.TBL_ACCOUNTS).Include(t => t.TBL_EXPENSESTYPE);
            return View(await tBL_EXPENSES.ToListAsync());
        }

        // GET: Expenses/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXPENSES tBL_EXPENSES = await db.TBL_EXPENSES.FindAsync(id);
            if (tBL_EXPENSES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_EXPENSES);
        }

        // GET: Expenses/Create
        public ActionResult Create()
        {
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account");
            ViewBag.ExpensesType_ID = new SelectList(db.TBL_EXPENSESTYPE, "ID", "ExpensesType");
            return View();
        }

        // POST: Expenses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Amount,Date,Note,Account_ID,ExpensesType_ID")] TBL_EXPENSES tBL_EXPENSES)
        {
            if (ModelState.IsValid)
            {
                TBL_ACCOUNTSTRANSACTION tBL_ACCOUNTSTRANSACTION= new TBL_ACCOUNTSTRANSACTION();
                var _Account = db.TBL_ACCOUNTS.Where(x => x.ID == tBL_EXPENSES.Account_ID).FirstOrDefault().Balance;
                tBL_EXPENSES.TBL_EXPENSESTYPE= db.TBL_EXPENSESTYPE.Where(x => x.ID == tBL_EXPENSES.ExpensesType_ID).FirstOrDefault();
                db.TBL_ACCOUNTS.Where(x => x.ID == tBL_EXPENSES.Account_ID).FirstOrDefault().Balance -= tBL_EXPENSES.Amount;
                tBL_EXPENSES.User_ID = User.Identity.GetUserId();
                tBL_EXPENSES.CreateDate = DateTime.Now.Date;
                db.TBL_EXPENSES.Add(tBL_EXPENSES);
                await db.SaveChangesAsync();
                try { tBL_ACCOUNTSTRANSACTION =(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_EXPENSES.Account_ID, CreateDate = DateTime.Now,
                    User_ID = User.Identity.GetUserId(), Quantity = tBL_EXPENSES.Amount, QBefore = _Account, QAfter = _Account - tBL_EXPENSES.Amount,
                    Note = " عمليه صرف رقم " + (tBL_EXPENSES.ID) + " تحت بند " + tBL_EXPENSES.TBL_EXPENSESTYPE.ExpensesType+" من حساب "+tBL_EXPENSES.TBL_ACCOUNTS.Account,  });
                    //if (db.GetValidationErrors().Count() == 0)
                        db.TBL_ACCOUNTSTRANSACTION.Add(tBL_ACCOUNTSTRANSACTION);
                    await db.SaveChangesAsync(); 
                }catch(Exception ex) 
                {
                    db.TBL_ACCOUNTSTRANSACTION.Remove(tBL_ACCOUNTSTRANSACTION);
                    db.TBL_ACCOUNTS.Where(x => x.ID == tBL_EXPENSES.Account_ID).FirstOrDefault().Balance += tBL_EXPENSES.Amount;
                    db.TBL_EXPENSES.Remove(tBL_EXPENSES);
                    await db.SaveChangesAsync();

                }
                
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_EXPENSES.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_EXPENSES.Account_ID);
            ViewBag.ExpensesType_ID = new SelectList(db.TBL_EXPENSESTYPE, "ID", "ExpensesType", tBL_EXPENSES.ExpensesType_ID);
            return View(tBL_EXPENSES);
        }

        // GET: Expenses/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXPENSES tBL_EXPENSES = await db.TBL_EXPENSES.FindAsync(id);
            if (tBL_EXPENSES == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_EXPENSES.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_EXPENSES.Account_ID);
            ViewBag.ExpensesType_ID = new SelectList(db.TBL_EXPENSESTYPE, "ID", "ExpensesType", tBL_EXPENSES.ExpensesType_ID);
            return View(tBL_EXPENSES);
        }

        // POST: Expenses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Amount,Date,Note,Account_ID,ExpensesType_ID,User_ID,CreateDate")] TBL_EXPENSES tBL_EXPENSES)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tBL_EXPENSES).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_EXPENSES.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_EXPENSES.Account_ID);
            ViewBag.ExpensesType_ID = new SelectList(db.TBL_EXPENSESTYPE, "ID", "ExpensesType", tBL_EXPENSES.ExpensesType_ID);
            return View(tBL_EXPENSES);
        }

        // GET: Expenses/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_EXPENSES tBL_EXPENSES = await db.TBL_EXPENSES.FindAsync(id);
            if (tBL_EXPENSES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_EXPENSES);
        }

        // POST: Expenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_EXPENSES tBL_EXPENSES = await db.TBL_EXPENSES.FindAsync(id);
            db.TBL_EXPENSES.Remove(tBL_EXPENSES);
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
