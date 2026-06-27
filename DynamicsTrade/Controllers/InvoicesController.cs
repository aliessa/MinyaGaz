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
using System.IO;
using System.Data.Entity.Migrations;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "User")]
    public class InvoicesController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();
        private TaxEntities Taxdb = new TaxEntities();

        // GET: Invoices
        public async Task<ActionResult> Index(string from, string to)
        {
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            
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

            var tBL_INVOICES = db.TBL_INVOICES
                .Where(x => x.Deleted == false && DbFunctions.TruncateTime(x.CreateDate) >= fromDateCompare && DbFunctions.TruncateTime(x.CreateDate) <= toDateCompare)
                .OrderByDescending(x => x.ID)
                .Include(t => t.TBL_ITEMS).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER);
                
            return View(await tBL_INVOICES.ToListAsync());
        }

        public async Task<ActionResult> WaitingOrder()
        {
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            var tBL_SHIPMENTs = db.TBL_SHIPMENT.Where(x=>x.Completed&&x.Invoiced==false&&x.Deleted==false&&x.TBL_CUSTOMER.Type_ID!=4).Include(t => t.TBL_ITEMS).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER);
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
            var tBL_SHIPMENT = db.TBL_SHIPMENT.Where(t => t.Completed == true&&t.Invoiced==false&&t.Deleted==false&&t.TBL_CUSTOMER.Type_ID==4)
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
                foreach (TBL_SHIPMENT tBL_SHIPMENT in model)
                {
                    if (tBL_SHIPMENT.Invoiced)
                    {
                        if (db.TBL_SHIPMENT.Find(tBL_SHIPMENT.ID).Invoiced == true)
                        {
                            ModelState.Clear();
                            var tBL_SHIPMENTnew = db.TBL_SHIPMENT.Where(t => t.Completed == true && t.Invoiced == false && t.Deleted == false && t.TBL_CUSTOMER.Type_ID == 4)
                                .Include(t => t.TBL_CUSTOMER).Include(t => t.TBL_ITEMS).ToList();
                            ViewBag.Error = "لم يتم الاصدار حاول مرة اخرى";
                            return View(tBL_SHIPMENTnew);
                        }
                    }
                }
                        //"ID,Quantity,Total,Customer_ID,Item_ID,Shipment_ID"
                        TBL_INVOICES tBL_INVOICES = new TBL_INVOICES();
                tBL_INVOICES.Quantity=model.Where(x=>x.Invoiced==true).Sum(x=>x.ActQuantity).Value;
                tBL_INVOICES.Total = model.Where(x => x.Invoiced == true).Sum(x=>x.TotalAmount).GetValueOrDefault();
                tBL_INVOICES.Customer_ID = 10001;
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
            if (tBL_SHIPMENT.Date.Date < DateTime.Now.Date)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تاريخ اذن الشحن غير صحيح برجاء تعديله لتاريخ اليوم";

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
                if (db.TBL_SHIPMENT.Where(x=>x.ID==tBL_INVOICES.Shipment_ID).FirstOrDefault().Invoiced == true)
                {
                    TempData["Error"] = Resources.Resource.AreSorry;
                    TempData["Message"] = "تم انشاء فاتوره مسبقاً";

                    return RedirectToAction("WaitingOrder");
                }
                tBL_INVOICES.User_ID = User.Identity.GetUserId();
                tBL_INVOICES.CreateDate = DateTime.Now;
                db.TBL_INVOICES.Add(tBL_INVOICES);
                var id =await db.SaveChangesAsync();
                db.TBL_SHIPMENT.Find(tBL_INVOICES.Shipment_ID).Invoiced = true;
                db.TBL_SHIPMENT.Find(tBL_INVOICES.Shipment_ID).Invoice_ID = tBL_INVOICES.ID;
                
                    await db.SaveChangesAsync();
                tBL_INVOICES = db.TBL_INVOICES.Include(x=>x.TBL_CUSTOMER).Where(z=>z.ID==tBL_INVOICES.ID).FirstOrDefault();
                List<TBL_EXTRATOTAL> tBL_ExtraTable = new List<TBL_EXTRATOTAL>();

                foreach (TBL_EXTRAFEES tBL_EXTRAFEES in tBL_INVOICES.TBL_CUSTOMER.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_INVOICES.Item_ID))
                {
                    tBL_ExtraTable.Add(new TBL_EXTRATOTAL()
                    {

                        ExtraFeesType_ID = tBL_EXTRAFEES.ExtraFeesType_ID,
                        ExtraFees_ID = tBL_EXTRAFEES.ID,
                        Quantity = tBL_INVOICES.Quantity,
                        Invoice_ID = tBL_INVOICES.ID,
                        Amount = tBL_EXTRAFEES.Amount,
                        Total = tBL_EXTRAFEES.Amount * tBL_INVOICES.Quantity,
                        CreateDate = DateTime.Now,Customer_ID = tBL_INVOICES.Customer_ID

                    });

                }
                db.TBL_EXTRATOTAL.AddRange(tBL_ExtraTable);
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
            if (tBL_INVOICES.Deleted)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حذف الفاتورة مسبقاً";
                return RedirectToAction("Index");
            }
            return View(tBL_INVOICES);
        }

        // POST: Invoices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.FindAsync(id);
            if (tBL_INVOICES.Shipment_ID == 0)
            {
                List<TBL_SHIPMENT> tBL_SHIPMENTs = db.TBL_SHIPMENT.Where(x => x.Invoice_ID == id).ToList();
                foreach(TBL_SHIPMENT _SHIPMENT in tBL_SHIPMENTs)
                {
                    _SHIPMENT.Invoice_ID = null;
                    _SHIPMENT.Invoiced = false;
                    db.TBL_SHIPMENT.AddOrUpdate(_SHIPMENT);
                }
                tBL_INVOICES.Deleted = true;
                tBL_INVOICES.User_ID = User.Identity.GetUserId();
                tBL_INVOICES.CreateDate = DateTime.Now;
                db.TBL_INVOICES.AddOrUpdate(tBL_INVOICES);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(tBL_INVOICES.Shipment_ID);
            tBL_SHIPMENT.Invoiced=false;
            tBL_SHIPMENT.Invoice_ID=null;
            tBL_INVOICES.Deleted = true;
            tBL_INVOICES.User_ID = User.Identity.GetUserId();
            tBL_INVOICES.CreateDate = DateTime.Now;
            db.TBL_SHIPMENT.AddOrUpdate(tBL_SHIPMENT);
            db.TBL_INVOICES.AddOrUpdate(tBL_INVOICES);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> SendTax(long? id)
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
        [HttpPost, ActionName("SendTax")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendTaxConfirmed(long id)
        {
            TBL_INVOICES tBL_INVOICES = await db.TBL_INVOICES.Include(x=>x.TBL_SHIPMENT).Include(z=>z.TBL_CUSTOMER)
                .Include(x=>x.TBL_ITEMS).Where(x=>x.ID==id).FirstOrDefaultAsync();
            List<TBL_TempDocument> tBL_TempDocuments = new List<TBL_TempDocument>();
            foreach(TBL_SHIPMENT tBL_SHIPMENT in tBL_INVOICES.TBL_SHIPMENT)
            {
                tBL_TempDocuments.Add(new TBL_TempDocument() {
                dateTimeIssued = tBL_INVOICES.CreateDate.Value,
                internalID = tBL_INVOICES.ID.ToString(),
                issuer_id ="327781874" ,
                itemCode = tBL_INVOICES.TBL_ITEMS.ItemCode,
                quantity = tBL_SHIPMENT.Quantity,
                receiver_id= tBL_INVOICES.TBL_CUSTOMER.TaxID
                });
            }
            if (tBL_TempDocuments.Count() == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            Taxdb.TBL_TempDocument.AddRange(tBL_TempDocuments);
            await Taxdb.SaveChangesAsync();

            long invid = tBL_INVOICES.ID;
            long idtest = tBL_TempDocuments.FirstOrDefault().ID;
            if (Taxdb.TBL_TempDocument.Where(x=>x.ID==idtest).Count()>0)
            {
                string url = "http://192.168.1.101:433/TDoc/allline/"+tBL_INVOICES.TBL_CUSTOMER.TaxID;
                HttpWebRequest webReq = (HttpWebRequest)WebRequest.Create(string.Format(url));
                webReq.Method = "GET";
                HttpWebResponse webResponse = (HttpWebResponse)webReq.GetResponse();

                //I don't use the response for anything right now. But I might log the response answer later on.   
                Stream answer = webResponse.GetResponseStream();
                StreamReader _recivedAnswer = new StreamReader(answer);
                db.TBL_INVOICES.Find(invid).Send = true;
                await db.SaveChangesAsync();
                return RedirectToAction("Index","Invoices");
            }
            else
            {
                return RedirectToAction("SendTax", new {id= invid });
                
            }




            //string messageToCallInPatient = "The doctor is ready to see you in 5 minutes. Please wait outside room " + roomName;
            //string url = "http://google.com";
            //HttpWebRequest webReq = (HttpWebRequest)WebRequest.Create(string.Format(url));
            //webReq.Method = "GET";
            //HttpWebResponse webResponse = (HttpWebResponse)webReq.GetResponse();

            ////I don't use the response for anything right now. But I might log the response answer later on.   
            //Stream answer = webResponse.GetResponseStream();
            //StreamReader _recivedAnswer = new StreamReader(answer);
            //return RedirectToAction("Index");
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
