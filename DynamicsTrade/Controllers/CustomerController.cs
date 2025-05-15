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
    [Authorize(Roles = "User")]
    public class CustomerController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Customer
        public async Task<ActionResult> Index()
        {
            var tBL_CUSTOMER = db.TBL_CUSTOMER.Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMERTYPE);
            return View(await tBL_CUSTOMER.ToListAsync());
        }

        // GET: Customer/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.FindAsync(id);
            if (tBL_CUSTOMER == null)
            {
                return HttpNotFound();
            }
            return View(tBL_CUSTOMER);
        }

        // GET: Customer/Create
        public ActionResult Create()
        {
            ViewBag.Type_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType");
            return View();
        }

        // POST: Customer/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Customer,Credit,Stock,Type_ID,CarID,Driver,CreateDate,User_ID,CreditMode,street,regionCity,governate,country,TaxID")] TBL_CUSTOMER tBL_CUSTOMER)
        {
            if (ModelState.IsValid)
            {
                tBL_CUSTOMER.User_ID=User.Identity.GetUserId();
                db.TBL_CUSTOMER.Add(tBL_CUSTOMER);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Type_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_CUSTOMER.Type_ID);
            return View(tBL_CUSTOMER);
        }

        // GET: Customer/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.FindAsync(id);
            if (tBL_CUSTOMER == null)
            {
                return HttpNotFound();
            }
            ViewBag.Type_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_CUSTOMER.Type_ID);
            return View(tBL_CUSTOMER);
        }

        // POST: Customer/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Customer,Balance,StockS,StockL,TaxID,CarID,Driver,Type_ID,CreditMode,street,regionCity,governate,country")] TBL_CUSTOMER tBL_CUSTOMER)
        {
            if (ModelState.IsValid)
            {
                tBL_CUSTOMER.User_ID = User.Identity.GetUserId();
                tBL_CUSTOMER.CreateDate = DateTime.Now;
                db.Entry(tBL_CUSTOMER).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Type_ID = new SelectList(db.TBL_CUSTOMERTYPE, "ID", "CusType", tBL_CUSTOMER.Type_ID);
            return View(tBL_CUSTOMER);
        }

        // GET: Customer/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.FindAsync(id);
            if (tBL_CUSTOMER == null)
            {
                return HttpNotFound();
            }
            if (tBL_CUSTOMER.Deleted)
            {
                ViewBag.activatingMessage = "تفعيل المتعهد";
            }
            else
            {
                ViewBag.activatingMessage = "الغاء تفعيل المتعهد";
            }
            return View(tBL_CUSTOMER);
        }

        // POST: Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.FindAsync(id);
            if (tBL_CUSTOMER.Deleted)
            {
                tBL_CUSTOMER.Deleted = false;
            }
            else
            {
                tBL_CUSTOMER.Deleted = true;
            }
            
            db.Entry(tBL_CUSTOMER).State = EntityState.Modified;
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
