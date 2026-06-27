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
        public async Task<ActionResult> AllIndex(string from, string to)
        {
            DateTime fromDate;
            DateTime toDate;
            
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                toDate = DateTime.Now;
            }
            else
            {
                fromDate = DateTime.Parse(from);
                toDate = DateTime.Parse(to);
            }
            
            ViewBag.from = fromDate.ToString("yyyy-MM-dd");
            ViewBag.to = toDate.ToString("yyyy-MM-dd");

            var fromDateCompare = fromDate.Date;
            var toDateCompare = toDate.Date;

            var tBL_PAYMENT = db.TBL_PAYMENT
                .Where(x => x.Deleted == false && DbFunctions.TruncateTime(x.Date) >= fromDateCompare && DbFunctions.TruncateTime(x.Date) <= toDateCompare)
                .Include(t => t.AspNetUser)
                .Include(t => t.TBL_ACCOUNTS)
                .Include(t => t.TBL_CUSTOMER)
                .OrderByDescending(x => x.ID)
                .AsNoTracking(); 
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
                using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        var customer = await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Customer_ID).SingleOrDefaultAsync();
                        var account = await db.TBL_ACCOUNTS.SqlQuery("SELECT * FROM TBL_ACCOUNTS WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Account_ID).SingleOrDefaultAsync();

                        var _credit = customer.Balance;
                        var _Account = account.Balance;
                        
                        account.Balance += tBL_PAYMENT.Amount;
                        customer.Balance += tBL_PAYMENT.Amount;
                        
                        tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                        tBL_PAYMENT.CreateDate = DateTime.Now;
                        db.TBL_PAYMENT.Add(tBL_PAYMENT);
                        await db.SaveChangesAsync();

                        db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_PAYMENT.Account_ID, CreateDate = DateTime.Now, User_ID = User.Identity.GetUserId(), Quantity = tBL_PAYMENT.Amount, QBefore = _Account, QAfter = _Account + tBL_PAYMENT.Amount, Note = " عمليه دفع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + account.Account, Coustomer_ID = tBL_PAYMENT.Customer_ID });
                        db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                        {
                            ActionID = tBL_PAYMENT.ID,
                            Quantity = tBL_PAYMENT.Amount,
                            QBefore = _credit,
                            QAfter = _credit + tBL_PAYMENT.Amount,
                            Customer_ID = tBL_PAYMENT.Customer_ID,
                            ActionType = true,
                            CreateDate = DateTime.Now,
                            Date = tBL_PAYMENT.Date,
                            User_ID = User.Identity.GetUserId(),
                            Note = " عمليه إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + account.Account + " من العميل " + customer.Customer
                        });
                        
                        await db.SaveChangesAsync();
                        transaction.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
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
                using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        TBL_PAYMENT _PAYMENT = db.TBL_PAYMENT.Where(w => w.ID == tBL_PAYMENT.ID).AsNoTracking().FirstOrDefault();

                        bool isComplexEdit = (_PAYMENT.Customer_ID != tBL_PAYMENT.Customer_ID) || (_PAYMENT.Account_ID != tBL_PAYMENT.Account_ID);

                        if (isComplexEdit)
                        {
                            // 1. Revert Old Transaction
                            var oldCustomer = await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", _PAYMENT.Customer_ID).SingleOrDefaultAsync();
                            var oldAccount = await db.TBL_ACCOUNTS.SqlQuery("SELECT * FROM TBL_ACCOUNTS WITH (UPDLOCK) WHERE ID = @p0", _PAYMENT.Account_ID).SingleOrDefaultAsync();

                            var _oldAccountBalance = oldAccount.Balance;
                            var _oldCredit = oldCustomer.Balance;

                            if (_oldAccountBalance - _PAYMENT.Amount < 0 || _oldCredit - _PAYMENT.Amount < 0)
                            {
                                transaction.Rollback();
                                ViewBag.Error = "لا يمكن تعديل هذا الإيداع لأن الرصيد لا يكفي لخصم المبلغ القديم.";
                                ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_PAYMENT.User_ID);
                                ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_PAYMENT.Account_ID);
                                ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_PAYMENT.Customer_ID);
                                return View(tBL_PAYMENT);
                            }

                            oldAccount.Balance -= _PAYMENT.Amount;
                            oldCustomer.Balance -= _PAYMENT.Amount;

                            db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { 
                                Account_ID = _PAYMENT.Account_ID, 
                                CreateDate = DateTime.Now, 
                                User_ID = User.Identity.GetUserId(), 
                                Quantity = -_PAYMENT.Amount, 
                                QBefore = _oldAccountBalance, 
                                QAfter = oldAccount.Balance, 
                                Note = " سحب لإلغاء إيداع (تعديل) رقم " + tBL_PAYMENT.ID + " من حساب " + oldAccount.Account, 
                                Coustomer_ID = _PAYMENT.Customer_ID 
                            });

                            db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                            {
                                ActionID = tBL_PAYMENT.ID,
                                Quantity = -_PAYMENT.Amount,
                                QBefore = _oldCredit,
                                QAfter = oldCustomer.Balance,
                                Customer_ID = _PAYMENT.Customer_ID,
                                ActionType = false,
                                CreateDate = DateTime.Now,
                                Date = tBL_PAYMENT.Date,
                                User_ID = User.Identity.GetUserId(),
                                Note = " سحب لإلغاء إيداع (تعديل) رقم " + (tBL_PAYMENT.ID) + " من حساب " + oldAccount.Account + " للعميل " + oldCustomer.Customer
                            });

                            // 2. Apply New Transaction
                            var newCustomer = tBL_PAYMENT.Customer_ID == _PAYMENT.Customer_ID ? oldCustomer : await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Customer_ID).SingleOrDefaultAsync();
                            var newAccount = tBL_PAYMENT.Account_ID == _PAYMENT.Account_ID ? oldAccount : await db.TBL_ACCOUNTS.SqlQuery("SELECT * FROM TBL_ACCOUNTS WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Account_ID).SingleOrDefaultAsync();

                            var _newAccountBalance = newAccount.Balance;
                            var _newCredit = newCustomer.Balance;

                            newAccount.Balance += tBL_PAYMENT.Amount;
                            newCustomer.Balance += tBL_PAYMENT.Amount;

                            tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                            tBL_PAYMENT.CreateDate = DateTime.Now.Date;
                            db.Entry(tBL_PAYMENT).State = EntityState.Modified;

                            db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { 
                                Account_ID = tBL_PAYMENT.Account_ID, 
                                CreateDate = DateTime.Now, 
                                User_ID = User.Identity.GetUserId(), 
                                Quantity = tBL_PAYMENT.Amount, 
                                QBefore = _newAccountBalance, 
                                QAfter = newAccount.Balance, 
                                Note = " إيداع بعد التعديل رقم " + tBL_PAYMENT.ID + " فى حساب " + newAccount.Account, 
                                Coustomer_ID = tBL_PAYMENT.Customer_ID 
                            });

                            db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                            {
                                ActionID = tBL_PAYMENT.ID,
                                Quantity = tBL_PAYMENT.Amount,
                                QBefore = _newCredit,
                                QAfter = newCustomer.Balance,
                                Customer_ID = tBL_PAYMENT.Customer_ID,
                                ActionType = true,
                                CreateDate = DateTime.Now,
                                Date = tBL_PAYMENT.Date,
                                User_ID = User.Identity.GetUserId(),
                                Note = " إيداع بعد التعديل رقم " + (tBL_PAYMENT.ID) + " فى حساب " + newAccount.Account + " من العميل " + newCustomer.Customer
                            });

                            await db.SaveChangesAsync();
                        }
                        else
                        {
                            if (_PAYMENT.Amount != tBL_PAYMENT.Amount)
                            {
                                var Q = tBL_PAYMENT.Amount - _PAYMENT.Amount;
                                var Actiontype = Q > 0;
                                
                                var customer = await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Customer_ID).SingleOrDefaultAsync();
                                var account = await db.TBL_ACCOUNTS.SqlQuery("SELECT * FROM TBL_ACCOUNTS WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Account_ID).SingleOrDefaultAsync();

                                var _AccountBalance = account.Balance;
                                var _Credit = customer.Balance;

                                if (_AccountBalance + Q < 0 || _Credit + Q < 0)
                                {
                                    transaction.Rollback();
                                    ViewBag.Error = "لا يمكن تعديل هذا الإيداع لأن الرصيد لا يكفي لخصم الفارق.";
                                    ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_PAYMENT.User_ID);
                                    ViewBag.Account_ID = new SelectList(db.TBL_ACCOUNTS, "ID", "Account", tBL_PAYMENT.Account_ID);
                                    ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_PAYMENT.Customer_ID);
                                    return View(tBL_PAYMENT);
                                }

                                account.Balance += Q;
                                customer.Balance += Q;

                                tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                                tBL_PAYMENT.CreateDate = DateTime.Now.Date;
                                db.Entry(tBL_PAYMENT).State = EntityState.Modified;

                                db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { 
                                    Account_ID = tBL_PAYMENT.Account_ID, 
                                    CreateDate = DateTime.Now, 
                                    User_ID = User.Identity.GetUserId(), 
                                    Quantity = Q, 
                                    QBefore = _AccountBalance, 
                                    QAfter = account.Balance, 
                                    Note = " تعديل مبلغ إيداع رقم " + tBL_PAYMENT.ID + " فى حساب " + account.Account, 
                                    Coustomer_ID = tBL_PAYMENT.Customer_ID 
                                });

                                db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                                {
                                    ActionID = tBL_PAYMENT.ID,
                                    Quantity = Q,
                                    QBefore = _Credit,
                                    QAfter = customer.Balance,
                                    Customer_ID = tBL_PAYMENT.Customer_ID,
                                    ActionType = Actiontype,
                                    CreateDate = DateTime.Now,
                                    Date = tBL_PAYMENT.Date,
                                    User_ID = User.Identity.GetUserId(),
                                    Note = " تعديل مبلغ إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + account.Account + " من العميل " + customer.Customer
                                });

                                await db.SaveChangesAsync();
                            }
                            else
                            {
                                db.Entry(tBL_PAYMENT).State = EntityState.Modified;
                                await db.SaveChangesAsync();
                                tBL_PAYMENT.User_ID = User.Identity.GetUserId();
                                tBL_PAYMENT.CreateDate = DateTime.Now.Date;
                            }
                        }

                        transaction.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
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
            using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                try
                {
                    TBL_PAYMENT tBL_PAYMENT = await db.TBL_PAYMENT.FindAsync(id);
                    var customer = await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Customer_ID).SingleOrDefaultAsync();
                    var account = await db.TBL_ACCOUNTS.SqlQuery("SELECT * FROM TBL_ACCOUNTS WITH (UPDLOCK) WHERE ID = @p0", tBL_PAYMENT.Account_ID).SingleOrDefaultAsync();

                    var _Account = account.Balance;
                    var _credit = customer.Balance;
                    
                    if (_Account - tBL_PAYMENT.Amount < 0)
                    {
                        TempData["Error"] = "عفواً";
                        TempData["Message"] = "لا يمكن حذف الإيداع لأن رصيد الحساب سيصبح بالسالب.";
                        transaction.Rollback();
                        return RedirectToAction("Index");
                    }
                    if (_credit - tBL_PAYMENT.Amount < 0)
                    {
                        TempData["Error"] = "عفواً";
                        TempData["Message"] = "لا يمكن حذف الإيداع لأن رصيد العميل سيصبح بالسالب.";
                        transaction.Rollback();
                        return RedirectToAction("Index");
                    }

                    account.Balance -= tBL_PAYMENT.Amount;
                    customer.Balance -= tBL_PAYMENT.Amount;
                    
                    db.TBL_ACCOUNTSTRANSACTION.Add(new TBL_ACCOUNTSTRANSACTION() { Account_ID = tBL_PAYMENT.Account_ID,
                        CreateDate = DateTime.Now,
                        User_ID = User.Identity.GetUserId(),
                        Quantity = tBL_PAYMENT.Amount,
                        QBefore = _Account, QAfter = _Account - tBL_PAYMENT.Amount,
                        Note = " حذف عمليه دفع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + account.Account,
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
                        Note = " عمليه حذف إيداع رقم " + (tBL_PAYMENT.ID) + " فى حساب " + account.Account + " من العميل " + customer.Customer
                    });
                    
                    tBL_PAYMENT.Deleted = true;
                    db.TBL_PAYMENT.AddOrUpdate(tBL_PAYMENT);
                    await db.SaveChangesAsync();
                    
                    transaction.Commit();
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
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
