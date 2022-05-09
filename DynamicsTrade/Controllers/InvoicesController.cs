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
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            var tBL_SHIPMENTs = db.TBL_SHIPMENT.Where(x=>x.Completed&&x.Invoiced!=true).Include(t => t.TBL_ITEMS).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER);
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
        public ActionResult Creates()
        {
            ModelState.Clear();
            var tBL_SHIPMENT = db.TBL_SHIPMENT.Where(t => t.Completed == true&&t.Invoiced==false&&t.TBL_CUSTOMER.Type_ID==4)
                .Include(t => t.TBL_CUSTOMER).Include(t => t.TBL_ITEMS).ToList();
            //var tBL_INVOICE = db.TBL_INVOICE.Include(t => t.TBL_AGREEMENT).Include(t => t.TBL_USER);
            
            return View(tBL_SHIPMENT);
        }
        [HttpPost]
        public async Task<ActionResult> Creates(List<TBL_SHIPMENT> model)
        {
            var ss = model;
            var kk = model;
            if (ModelState.IsValid)
            {
                //"ID,Quantity,Total,Customer_ID,Item_ID,Shipment_ID"
                TBL_INVOICES tBL_INVOICES = new TBL_INVOICES();
                tBL_INVOICES.Quantity=model.Sum(x=>x.ActQuantity).ToString();
                tBL_INVOICES.Total = model.Sum(x=>x.TotalAmount).GetValueOrDefault();
                tBL_INVOICES.Customer_ID = 2;
                tBL_INVOICES.Item_ID = model.FirstOrDefault().Item_ID;
                tBL_INVOICES.User_ID = User.Identity.GetUserId();
                tBL_INVOICES.CreateDate = DateTime.Now;
                db.TBL_INVOICES.Add(tBL_INVOICES);
                var id = await db.SaveChangesAsync();
                foreach (TBL_SHIPMENT tBL_SHIPMENT in model)
                {
                    
                    
                    
                    
                    
                    if (tBL_SHIPMENT.Invoiced )
                    {
                        db.TBL_SHIPMENT.Find(tBL_SHIPMENT.ID).Invoiced = true;
                        db.TBL_SHIPMENT.Find(tBL_SHIPMENT.ID).Invoice_ID = tBL_INVOICES.ID;
                        await db.SaveChangesAsync();
                        

                    }
                    db.SaveChanges();

                }


                //db.TBL_INVOICE.AddOrUpdate(tBL_INVOICE);
                //await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            //ViewBag.Agremant_ID = new SelectList(db.TBL_AGREEMENT, "ID", "Name", tBL_INVOICE.Agremant_ID);
            //ViewBag.User_ID = new SelectList(db.TBL_USER, "ID", "Name", tBL_INVOICE.User_ID);
            return View(model);
        }
        // GET: Invoices/Create
        public ActionResult Create(long id)
        {
            
            TBL_SHIPMENT tBL_SHIPMENT = db.TBL_SHIPMENT.Find(id);
            if (tBL_SHIPMENT.TBL_CUSTOMER.Type_ID == 4)
            {
                TempData["Error"]   = Resources.Resource.AreSorry;
                TempData["Message"] = Resources.Resource.CustomerCantInvoice;

                return RedirectToAction("WaitingOrder");
                return View("ErrorData");
            }
            if (tBL_SHIPMENT.Invoiced == true)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم انشاء فاتوره مسبقاً";

                return RedirectToAction("WaitingOrder");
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
                var id =await db.SaveChangesAsync();
                db.TBL_SHIPMENT.Find(tBL_INVOICES.Shipment_ID).Invoiced = true;
                db.TBL_SHIPMENT.Find(tBL_INVOICES.Shipment_ID).Invoice_ID = tBL_INVOICES.ID;
                await db.SaveChangesAsync();


                return RedirectToAction("Invoice", "Shipment", new { id = tBL_INVOICES.ID, type = "pdf" });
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
