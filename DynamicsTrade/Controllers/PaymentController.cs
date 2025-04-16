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
    public class PaymentController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Payment
        public async Task<ActionResult> Index()
        {
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            DateTime date = DateTime.Now.Date;
            var tBL_PAYMENT = db.TBL_PAYMENT.Where(x=> DbFunctions.TruncateTime(x.Date)==date&&x.Deleted==false).Include(t => t.AspNetUser).Include(t => t.TBL_ACCOUNTS).Include(t => t.TBL_CUSTOMER).OrderByDescending(x=>x.ID);
            return View(await tBL_PAYMENT.ToListAsync());
        }
        public async Task<ActionResult> AllIndex()
        {
            DateTime date = DateTime.Now.Date;
            var tBL_PAYMENT = db.TBL_PAYMENT
                .Where(x => x.Deleted == false)
                .Include(t => t.AspNetUser)
                .Include(t => t.TBL_ACCOUNTS)
                .Include(t => t.TBL_CUSTOMER)
                .OrderByDescending(x => x.ID)
                .AsNoTracking(); // Added AsNoTracking for performance improvement
            return View(await tBL_PAYMENT.ToListAsync());
        }
        public async Task<ActionResult> AccTrans(int id)
        {
            var tbl_accTrans = db.TBL_ACCOUNTSTRANSACTION.Where(i=>i.Account_ID==id).Include(t => t.AspNetUser).Include(t => t.TBL_ACCOUNTS).Include(t => t.TBL_CUSTOMER);
            return View(await tbl_accTrans.ToListAsync());
        }

        // GET: Payment/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_PAYMENT tBL_PAYMENT = await db.TBL_PAYMENT.FindAsync(id);
            if (tBL_PAYMENT == null)
            {
                return HttpNotFound();
            }
            return View(tBL_PAYMENT);
        }

        // GET: Payment/Create
        public ActionResult Create()
        {
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account");
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer");
            return View();
        }

        // POST: Payment/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Amount,Note,Date,Account_ID,Customer_ID")] TBL_PAYMENT tBL_PAYMENT)
        {
            if (ModelState.IsValid)
            {
                var _credit = db.TBL_CUSTOMER.Where(c => c.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance;
                var _Account = db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance;
                db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance += tBL_PAYMENT.Amount;
                db.TBL_CUSTOMER.Where(c => c.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance += tBL_PAYMENT.Amount;
                tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                tBL_PAYMENT.CreateDate = DateTime.Now;
                db.TBL_PAYMENT.Add(tBL_PAYMENT);
                await db.SaveChangesAsync();
                db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() {Account_ID=tBL_PAYMENT.Account_ID,CreateDate=DateTime.Now,User_ID= User.Identity.GetUserId(),Quantity=tBL_PAYMENT.Amount,QBefore=_Account,QAfter=_Account+tBL_PAYMENT.Amount,Note=" عمليه دفع رقم "+ (tBL_PAYMENT.ID)+" فى حساب "+tBL_PAYMENT.TBL_ACCOUNTS.Account,Coustomer_ID=tBL_PAYMENT.Customer_ID });
                db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                {
                    ActionID = tBL_PAYMENT.ID,
                    Quantity = tBL_PAYMENT.Amount,
                    QBefore = _credit,
                    QAfter = _credit + tBL_PAYMENT.Amount,
                    Customer_ID = tBL_PAYMENT.Customer_ID,ActionType=true,
                    CreateDate = DateTime.Now,
                    Date = tBL_PAYMENT.Date,
                    User_ID = User.Identity.GetUserId(),
                    Note = " عمليه إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account+" من العميل "+tBL_PAYMENT.TBL_CUSTOMER.Customer
                });
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_PAYMENT.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_PAYMENT.Account_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_PAYMENT.Customer_ID);
            return View(tBL_PAYMENT);
        }

        // GET: Payment/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_PAYMENT tBL_PAYMENT = await db.TBL_PAYMENT.FindAsync(id);
            if (tBL_PAYMENT == null)
            {
                return HttpNotFound();
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_PAYMENT.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_PAYMENT.Account_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_PAYMENT.Customer_ID);
            return View(tBL_PAYMENT);
        }

        // POST: Payment/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Amount,Note,Date,Account_ID,Customer_ID,User_ID,CreateDate")] TBL_PAYMENT tBL_PAYMENT)
        {
            if (ModelState.IsValid)
            {
                TBL_PAYMENT _PAYMENT = db.TBL_PAYMENT.Where(w => w.ID == tBL_PAYMENT.ID).AsNoTracking().FirstOrDefault();
                var _Account = db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).AsNoTracking().FirstOrDefault().Balance;
                var _credit = db.TBL_CUSTOMER.Where(x => x.ID == tBL_PAYMENT.Customer_ID).AsNoTracking().FirstOrDefault().Balance;
                var _After = _Account;
                //decimal QS =0;
                if (_PAYMENT.Amount != tBL_PAYMENT.Amount)
                {
                    var Q = tBL_PAYMENT.Amount - _PAYMENT.Amount;
                    var Actiontype = false;
                    if(Q > 0)
                    {
                        Actiontype = true;
                    }
                    db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance += Q;
                    db.TBL_CUSTOMER.Where(x => x.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance += Q;
                    _After += Q;
                    //QS = Q*-1;
                    tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                    tBL_PAYMENT.CreateDate = DateTime.Now.Date;
                    db.Entry(tBL_PAYMENT).State = EntityState.Modified;
                    db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_PAYMENT.Account_ID,
                        CreateDate = DateTime.Now, User_ID = User.Identity.GetUserId(),
                        Quantity = Q, QBefore = _Account, QAfter = _After, Note = " عمليه تعديل دفع رقم " + tBL_PAYMENT.ID + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account, Coustomer_ID = tBL_PAYMENT.Customer_ID });
                    db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                    {
                        ActionID = tBL_PAYMENT.ID,
                        Quantity = Q,
                        QBefore = _credit,
                        QAfter = _credit + Q,
                        Customer_ID = tBL_PAYMENT.Customer_ID,
                        ActionType = Actiontype,
                        CreateDate = DateTime.Now,
                        Date = tBL_PAYMENT.Date,
                        User_ID = User.Identity.GetUserId(),
                        Note = " عمليه تعديل إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account + " من العميل " + tBL_PAYMENT.TBL_CUSTOMER.Customer
                    });
                    await db.SaveChangesAsync();

                }
                //else if (_PAYMENT.Amount < tBL_PAYMENT.Amount)
                //{
                //    var Q = tBL_PAYMENT.Amount - _PAYMENT.Amount;
                //    db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance += Q;
                //    db.TBL_CUSTOMER.Where(x => x.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance += Q;
                //    _After += Q;
                //    QS = Q;
                //    tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                //    tBL_PAYMENT.CreateDate = DateTime.Now.Date;
                //    db.Entry(tBL_PAYMENT).State = EntityState.Modified;
                //    db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_PAYMENT.Account_ID, CreateDate = DateTime.Now, User_ID = User.Identity.GetUserId(), Quantity = QS, QBefore = _Account, QAfter = _After, Note = " عمليه تعديل دفع رقم " + tBL_PAYMENT.ID + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account, Coustomer_ID = tBL_PAYMENT.Customer_ID });
                //    await db.SaveChangesAsync();
                //}
                else
                {
                    db.Entry(tBL_PAYMENT).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                    tBL_PAYMENT.CreateDate = DateTime.Now.Date;

                }


                return RedirectToAction("Index");
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_PAYMENT.User_ID);
            ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_PAYMENT.Account_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_PAYMENT.Customer_ID);
            return View(tBL_PAYMENT);
        }

        // GET: Payment/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            TBL_PAYMENT tBL_PAYMENT = await db.TBL_PAYMENT.FindAsync(id);
            
            if (tBL_PAYMENT == null)
            {
                return HttpNotFound();
            }
            if (tBL_PAYMENT.Deleted)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حذف الايداع مسبقاً";
                return RedirectToAction("Index");
            }
            return View(tBL_PAYMENT);
        }

        // POST: Payment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_PAYMENT tBL_PAYMENT = await db.TBL_PAYMENT.FindAsync(id);
            var _Account = db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance;
            var _credit = db.TBL_CUSTOMER.Where(x => x.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance;
            db.TBL_ACCOUNTS.Where(x => x.ID == tBL_PAYMENT.Account_ID).FirstOrDefault().Balance -= tBL_PAYMENT.Amount;
            db.TBL_CUSTOMER.Where(c => c.ID == tBL_PAYMENT.Customer_ID).FirstOrDefault().Balance -= tBL_PAYMENT.Amount;
            db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_PAYMENT.Account_ID,
                CreateDate = DateTime.Now,
                User_ID = User.Identity.GetUserId(),
                Quantity = tBL_PAYMENT.Amount,
                QBefore = _Account, QAfter = _Account - tBL_PAYMENT.Amount,
                Note = " حذف عمليه دفع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account,
                Coustomer_ID = tBL_PAYMENT.Customer_ID });
            db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
            {
                ActionID = tBL_PAYMENT.ID,
                Quantity = -tBL_PAYMENT.Amount,
                QBefore = _credit,
                QAfter = _credit - tBL_PAYMENT.Amount,
                Customer_ID = tBL_PAYMENT.Customer_ID,
                ActionType = false,
                Date = tBL_PAYMENT.Date,
                CreateDate = DateTime.Now,
                User_ID = User.Identity.GetUserId(),
                Note = " عمليه حذف إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + tBL_PAYMENT.TBL_ACCOUNTS.Account + " من العميل " + tBL_PAYMENT.TBL_CUSTOMER.Customer
            });
            tBL_PAYMENT.Deleted = true;
            db.TBL_PAYMENT.AddOrUpdate(tBL_PAYMENT);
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
