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
    public class InvoicesController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Invoices
        public async Task<ActionResult> Index()
        {
            var tBL_INVOICES = db.TBL_INVOICES.Include(t => t.TBL_ITEMS).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER);
            return View(await tBL_INVOICES.ToListAsync());
        }

        public async Task<ActionResult> WaitingOrder()
        {
            var tBL_SHIPMENTs = db.TBL_SHIPMENT.Where(x=>x.Completed).Include(t => t.TBL_ITEMS).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER);
            return View(await tBL_SHIPMENTs.ToListAsync());
        }

        // GET: Invoices/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.FindAsync(id);
            if (tBL_INVOICES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_INVOICES);
        }

        // GET: Invoices/Create
        public ActionResult Create(long id)
        {
            
            TBL_SHIPMENT tBL_SHIPMENT = db.TBL_SHIPMENT.Find(id);
            if (tBL_SHIPMENT.TBL_CUSTOMER.Type_ID == 4)
            {
                ViewBag.Error = Resources.Resource.AreSorry;
                ViewBag.Message = Resources.Resource.CustomerCantInvoice;
                return View("ErrorData");
            }
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS.Where(x=>x.ID== tBL_SHIPMENT.Item_ID), "ID", "Item");
            ViewBag.Shipment_ID = new SelectList(db.TBL_SHIPMENT.Where(x => x.ID == tBL_SHIPMENT.ID), "ID", "ID");
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID), "ID", "Customer" );
            ViewBag.Total = tBL_SHIPMENT.TotalAmount;
            ViewBag.Quantity=tBL_SHIPMENT.ActQuantity;
            return View();
        }

        // POST: Invoices/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Quantity,Total,Customer_ID,Item_ID,Shipment_ID")] TBL_INVOICES tBL_INVOICES)
        {
            if (ModelState.IsValid)
            {
                tBL_INVOICES.User_ID = User.Identity.GetUserId();
                tBL_INVOICES.CreateDate = DateTime.Now;
                db.TBL_INVOICES.Add(tBL_INVOICES);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS.Where(x => x.ID == tBL_INVOICES.Item_ID), "ID", "Item");
            ViewBag.Shipment_ID = new SelectList(db.TBL_SHIPMENT.Where(x => x.ID == tBL_INVOICES.ID), "ID", "ID");
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x => x.ID == tBL_INVOICES.Customer_ID), "ID", "Customer");
            ViewBag.Total = tBL_INVOICES.Total;
            ViewBag.Quantity = tBL_INVOICES.Quantity;
            return View(tBL_INVOICES);
        }

        // GET: Invoices/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.FindAsync(id);
            if (tBL_INVOICES == null)
            {
                return HttpNotFound();
            }
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_INVOICES.Item_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_INVOICES.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_INVOICES.Customer_ID);
            return View(tBL_INVOICES);
        }

        // POST: Invoices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Quantity,Total,Customer_ID,Item_ID,Shipment_ID,CreateDate,User_ID")] TBL_INVOICES tBL_INVOICES)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tBL_INVOICES).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_INVOICES.Item_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_INVOICES.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_INVOICES.Customer_ID);
            return View(tBL_INVOICES);
        }

        // GET: Invoices/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.FindAsync(id);
            if (tBL_INVOICES == null)
            {
                return HttpNotFound();
            }
            return View(tBL_INVOICES);
        }

        // POST: Invoices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.FindAsync(id);
            db.TBL_INVOICES.Remove(tBL_INVOICES);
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
