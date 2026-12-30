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
using System.Text;
using System.Data.Entity.Migrations;
using Microsoft.Reporting.WebForms;
using System.IO;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "User")]
    public class ShipmentController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Shipment
        public async Task<ActionResult> Index()
        {
            ViewBag.Error = TempData["Error"];
            ViewBag.Message = TempData["Message"];
            var tBL_SHIPMENT = db.TBL_SHIPMENT.Where(x => x.Completed == false && x.Deleted == false).OrderByDescending(x=>x.ID).Include(t => t.AspNetUser).Include(t => t.TBL_ITEMS).Include(t => t.TBL_CUSTOMER);
            return View(await tBL_SHIPMENT.ToListAsync());
        }


        // GET: Shipment/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(id);
            if (tBL_SHIPMENT == null)
            {
                return HttpNotFound();
            }
            return View(tBL_SHIPMENT);
        }
        public async Task<ActionResult> Send(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            if (db.TBL_SHIPMENT.Find(id).Date.Date < DateTime.Now.Date)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تاريخ إذن شحن فى اليوم السابق !؟؟";
                return RedirectToAction("Index");
            }

            using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                try
                {
                    TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(id);

                    if (tBL_SHIPMENT == null)
                    {
                        return HttpNotFound();
                    }
                    if (db.TBL_SHIPMENT.Where(x => x.Customer_ID == tBL_SHIPMENT.Customer_ID && x.TBL_CUSTOMER.Type_ID == 2 && x.Completed && !x.Deleted && !x.Invoiced).Count() > 0)
                    {
                        TempData["Error"] = Resources.Resource.AreSorry;
                        TempData["Message"] = "يوجد إذن شحن فى اصدار الفواتير  لم يكتمل !؟؟";
                        return RedirectToAction("Index");
                    }
                    if (tBL_SHIPMENT.Completed)
                    {
                        TempData["Error"] = Resources.Resource.AreSorry;
                        TempData["Message"] = "تم حفظ اذن الشحن مسبقاً";
                        return RedirectToAction("Index");
                    }
                    
                    TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.SqlQuery("SELECT * FROM TBL_CUSTOMER WITH (UPDLOCK) WHERE ID = @p0", tBL_SHIPMENT.Customer_ID).SingleOrDefaultAsync();
                    if (tBL_CUSTOMER.Balance < tBL_SHIPMENT.TotalAmount.Value && tBL_CUSTOMER.CreditMode == false)
                    {
                        TempData["Error"] = Resources.Resource.AreSorry + "   [" + tBL_SHIPMENT.ID + "]   ";
                        TempData["Message"] = Resources.Resource.NotHaveBalance;
                        return RedirectToAction("Index");
                    }
                    
                    TBL_WS tBL_WS = await db.TBL_WS.SqlQuery("SELECT TOP 1 * FROM TBL_WS WITH (UPDLOCK)").SingleOrDefaultAsync();
                    if (tBL_WS.EquationRate == null)
                    {
                        TempData["Error"] = Resources.Resource.AreSorry;
                        TempData["Message"] = Resources.Resource.NotHaveGazRate;
                        return RedirectToAction("Index");
                    }
                    if (tBL_WS.Quantity < tBL_SHIPMENT.Quantity / tBL_WS.EquationRate)
                    {
                        TempData["Error"] = Resources.Resource.AreSorry;
                        TempData["Message"] = Resources.Resource.NotHaveGazInStation;
                        return RedirectToAction("Index");
                    }


                    tBL_SHIPMENT.Completed = true;
                    var _Balance = tBL_CUSTOMER.Balance;
                    var _WS = tBL_WS.Quantity;
                    tBL_CUSTOMER.Balance -= tBL_SHIPMENT.TotalAmount.Value;

                    if (tBL_SHIPMENT.Item_ID == 1)
                    {
                        tBL_WS.Quantity -= Math.Round(tBL_SHIPMENT.ActQuantity.Value / tBL_WS.EquationRate.Value, 4);
                        db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                        {
                            Note = " عمليه خروج اذن شحن رقم " + tBL_SHIPMENT.ID + " تخصم من المخازن ",
                            Quantity = Math.Round(tBL_SHIPMENT.ActQuantity.Value / tBL_WS.EquationRate.Value, 4),
                            QBefore = _WS.ToString(),
                            QAfter = tBL_WS.Quantity.ToString(),
                            WS_ID = tBL_WS.ID,
                            TransType = "خصم",
                            CreateDate = DateTime.Now,
                            Date = tBL_SHIPMENT.Date,
                            User_ID = User.Identity.GetUserId(),
                        });
                    }
                    else if (tBL_SHIPMENT.Item_ID == 2)
                    {
                        tBL_WS.Quantity -= Math.Round(((tBL_SHIPMENT.ActQuantity.Value * 2) / tBL_WS.EquationRate.Value), 4);
                        db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                        {
                            Note = " عمليه خروج اذن شحن رقم " + tBL_SHIPMENT.ID + " تخصم من المخازن ",
                            Quantity = Math.Round(((tBL_SHIPMENT.ActQuantity.Value * 2) / tBL_WS.EquationRate.Value), 4),
                            QBefore = _WS.ToString(),
                            QAfter = tBL_WS.Quantity.ToString(),
                            WS_ID = tBL_WS.ID,
                            TransType = "خصم",
                            CreateDate = DateTime.Now,
                            Date = tBL_SHIPMENT.Date,
                            User_ID = User.Identity.GetUserId(),
                        });
                    }
                    db.TBL_WS.AddOrUpdate(tBL_WS);
                    db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                    {
                        ActionID = tBL_SHIPMENT.ID,
                        Quantity = tBL_SHIPMENT.TotalAmount.Value,
                        QBefore = _Balance,
                        QAfter = tBL_CUSTOMER.Balance,
                        Customer_ID = tBL_CUSTOMER.ID,
                        ActionType = false,
                        CreateDate = DateTime.Now,
                        Date = tBL_SHIPMENT.Date,
                        User_ID = User.Identity.GetUserId(),
                        Note = " عمليه شحن رقم " + tBL_SHIPMENT.ID + " تخصم من حساب العميل " + tBL_CUSTOMER.Customer
                    });


                    await db.SaveChangesAsync();
                    transaction.Commit();

                    return RedirectToAction("Create", "Invoices", new { id = tBL_SHIPMENT.ID });
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // GET: Shipment/Create
        public ActionResult Create(long id)
        {
            if (db.TBL_CLOSING.OrderByDescending(x=>x.ID).FirstOrDefault().Date.Month != DateTime.Now.Month)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = Resources.Resource.ClosingError;
                return RedirectToAction("Index","Closing");
            }
            TBL_SHIPMENT tBL_SHIPMENT = new TBL_SHIPMENT();
            tBL_SHIPMENT.Date = DateTime.Now;
            tBL_SHIPMENT.CarID = db.TBL_CUSTOMER.Find(id).CarID;
            tBL_SHIPMENT.Driver = db.TBL_CUSTOMER.Find(id).Driver;
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Name");
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item");
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x => x.ID == id), "ID", "Customer");
            return View(tBL_SHIPMENT);
        }

        // POST: Shipment/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Date,Quantity,CarID,Driver,Customer_ID,Item_ID")] TBL_SHIPMENT tBL_SHIPMENT)
        {
            if (ModelState.IsValid)
            {
                
                var _price = db.TBL_ITEMS.Where(x => x.ID == tBL_SHIPMENT.Item_ID).FirstOrDefaultAsync().Result.Price;
                var _customer = db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).AsNoTracking().FirstOrDefault();
                //var dd = db.TBL_SHIPMENT.Where(x => x.Customer_ID == tBL_SHIPMENT.Customer_ID).Sum(x => x.TotalAmount).GetValueOrDefault();

                if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                {
                    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_SHIPMENT.Item_ID))
                    {
                        _price += tBL_EXTRAFEES.Amount;
                    }
                }

                if ((tBL_SHIPMENT.Quantity * _price) <= _customer.Balance - db.TBL_SHIPMENT.Where(x => x.Customer_ID == tBL_SHIPMENT.Customer_ID && x.Completed == false && x.Deleted == false).Sum(x => x.TotalAmount).GetValueOrDefault() || _customer.CreditMode)
                {
                    if (tBL_SHIPMENT.Item_ID == 1)
                    {

                        if (tBL_SHIPMENT.Quantity <= _customer.StockS || DateTime.Now.Day < 15)
                        {
                            //if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                            //{
                            //    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x=>x.Item_ID==1))
                            //    {
                            //        _price += tBL_EXTRAFEES.Amount;
                            //    }
                            //}
                            tBL_SHIPMENT.TotalAmount = tBL_SHIPMENT.Quantity * _price;
                            tBL_SHIPMENT.CreateDate = DateTime.Now;
                            tBL_SHIPMENT.User_ID = User.Identity.GetUserId();
                            tBL_SHIPMENT.ActQuantity = tBL_SHIPMENT.Quantity;
                            db.TBL_CUSTOMER.Where(_x => _x.ID == tBL_SHIPMENT.Customer_ID).FirstOrDefault().StockS -= tBL_SHIPMENT.Quantity;
                            db.TBL_SHIPMENT.Add(tBL_SHIPMENT);
                            await db.SaveChangesAsync();
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ViewBag.Error = Resources.Resource.AreSorry;
                            ViewBag.Message = Resources.Resource.NotHaveStock;
                            return View("ErrorData");
                        }
                    }
                    else if (tBL_SHIPMENT.Item_ID == 2)
                    {
                        if (tBL_SHIPMENT.Quantity <= _customer.StockL || DateTime.Now.Day < 15)
                        {
                            //if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                            //{
                            //    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == 2))
                            //    {
                            //        _price += tBL_EXTRAFEES.Amount;
                            //    }
                            //}
                            tBL_SHIPMENT.TotalAmount = tBL_SHIPMENT.Quantity * _price;
                            tBL_SHIPMENT.CreateDate = DateTime.Now;
                            tBL_SHIPMENT.User_ID = User.Identity.GetUserId();
                            tBL_SHIPMENT.ActQuantity = tBL_SHIPMENT.Quantity;
                            db.TBL_CUSTOMER.Where(_x => _x.ID == tBL_SHIPMENT.Customer_ID).FirstOrDefault().StockL -= tBL_SHIPMENT.Quantity;
                            db.TBL_SHIPMENT.Add(tBL_SHIPMENT);
                            try { await db.SaveChangesAsync(); }
                            catch (Exception ex)
                            {
                                var ss = ex.ToString();
                            }

                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ViewBag.Error = Resources.Resource.AreSorry;
                            ViewBag.Message = Resources.Resource.NotHaveStock;
                            return View("ErrorData");
                        }
                    }


                }
                else
                {
                    ViewBag.Error = Resources.Resource.AreSorry;
                    ViewBag.Message = Resources.Resource.NotHaveBalance;
                    return View("ErrorData");
                }
            }
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_SHIPMENT.User_ID);
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_SHIPMENT.Item_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID), "ID", "Customer");
            return View(tBL_SHIPMENT);
        }

        // GET: Shipment/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(id);
            if (tBL_SHIPMENT == null)
            {
                return HttpNotFound();
            }
            if (tBL_SHIPMENT.Completed)
            {
                ViewBag.Error = Resources.Resource.AreSorry;
                ViewBag.Message = "تم الحفظ";
                return View("ErrorData");
            }
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_SHIPMENT.User_ID);
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_SHIPMENT.Item_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_SHIPMENT.Customer_ID);
            return View(tBL_SHIPMENT);
        }

        // POST: Shipment/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Date,Quantity,CarID,Driver,Customer_ID,Item_ID")] TBL_SHIPMENT tBL_SHIPMENT)
        {
            if (ModelState.IsValid)
            {
                var originalShipment = await db.TBL_SHIPMENT.AsNoTracking().FirstOrDefaultAsync(x => x.ID == tBL_SHIPMENT.ID);
                if (originalShipment == null)
                {
                    return HttpNotFound();
                }
                if (originalShipment.Completed)
                {
                    ViewBag.Error = Resources.Resource.AreSorry;
                    ViewBag.Message = "تم الحفظ";
                    return View("ErrorData");
                }

                var oldCustomer = await db.TBL_CUSTOMER.FirstOrDefaultAsync(x => x.ID == originalShipment.Customer_ID);
                if (originalShipment.Item_ID == 1)
                {
                    oldCustomer.StockS += originalShipment.Quantity;
                }
                else if (originalShipment.Item_ID == 2)
                {
                    oldCustomer.StockL += originalShipment.Quantity;
                }

                var newCustomer = (originalShipment.Customer_ID == tBL_SHIPMENT.Customer_ID) ? oldCustomer : await db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).FirstOrDefaultAsync();
                
                if (newCustomer.TBL_CUSTOMERTYPE == null)
                {
                    newCustomer = await db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).FirstOrDefaultAsync();
                }

                var newPrice = db.TBL_ITEMS.FirstOrDefault(x => x.ID == tBL_SHIPMENT.Item_ID).Price;
                if (newCustomer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                {
                    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in newCustomer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_SHIPMENT.Item_ID))
                    {
                        newPrice += tBL_EXTRAFEES.Amount;
                    }
                }

                decimal newTotalAmount = tBL_SHIPMENT.Quantity * newPrice;

                decimal existingUncompletedSum = db.TBL_SHIPMENT
                    .Where(x => x.Customer_ID == tBL_SHIPMENT.Customer_ID && x.Completed == false && x.Deleted == false && x.ID != tBL_SHIPMENT.ID)
                    .Sum(x => (decimal?)x.TotalAmount) ?? 0;

                if (newTotalAmount <= newCustomer.Balance - existingUncompletedSum || newCustomer.CreditMode)
                {
                    if (tBL_SHIPMENT.Item_ID == 1)
                    {
                        if (tBL_SHIPMENT.Quantity <= newCustomer.StockS || DateTime.Now.Day < 15)
                        {
                            newCustomer.StockS -= tBL_SHIPMENT.Quantity;
                        }
                        else
                        {
                            ViewBag.Error = Resources.Resource.AreSorry;
                            ViewBag.Message = "الحصة لا تكفي";
                            return View("ErrorData");
                        }
                    }
                    else if (tBL_SHIPMENT.Item_ID == 2)
                    {
                        if (tBL_SHIPMENT.Quantity <= newCustomer.StockL || DateTime.Now.Day < 15)
                        {
                            newCustomer.StockL -= tBL_SHIPMENT.Quantity;
                        }
                        else
                        {
                            ViewBag.Error = Resources.Resource.AreSorry;
                            ViewBag.Message = "الحصة لا تكفي";
                            return View("ErrorData");
                        }
                    }

                    var shipmentToUpdate = await db.TBL_SHIPMENT.FindAsync(tBL_SHIPMENT.ID);
                    shipmentToUpdate.Date = tBL_SHIPMENT.Date;
                    shipmentToUpdate.Quantity = tBL_SHIPMENT.Quantity;
                    shipmentToUpdate.ActQuantity = tBL_SHIPMENT.Quantity;
                    shipmentToUpdate.CarID = tBL_SHIPMENT.CarID;
                    shipmentToUpdate.Driver = tBL_SHIPMENT.Driver;
                    shipmentToUpdate.Customer_ID = tBL_SHIPMENT.Customer_ID;
                    shipmentToUpdate.Item_ID = tBL_SHIPMENT.Item_ID;
                    shipmentToUpdate.TotalAmount = newTotalAmount;
                    shipmentToUpdate.User_ID = User.Identity.GetUserId();

                    db.Entry(shipmentToUpdate).State = EntityState.Modified;
                    db.Entry(newCustomer).State = EntityState.Modified;
                    if (oldCustomer.ID != newCustomer.ID)
                    {
                        db.Entry(oldCustomer).State = EntityState.Modified;
                    }

                    await db.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = Resources.Resource.AreSorry;
                    ViewBag.Message = Resources.Resource.NotHaveBalance;
                    return View("ErrorData");
                }
            }
            
            ViewBag.Item_ID = new SelectList(db.TBL_ITEMS, "ID", "Item", tBL_SHIPMENT.Item_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_SHIPMENT.Customer_ID);
            return View(tBL_SHIPMENT);
        }

        // GET: Shipment/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(id);
            if (tBL_SHIPMENT == null)
            {
                return HttpNotFound();
            }
            if (tBL_SHIPMENT.Deleted)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حذف اذن الشحن مسبقاً";
                return RedirectToAction("Index");
            }
            return View(tBL_SHIPMENT);
        }

        // POST: Shipment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_SHIPMENT tBL_SHIPMENT = await db.TBL_SHIPMENT.FindAsync(id);
            if (tBL_SHIPMENT.Deleted)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حذف اذن الشحن مسبقاً";
                return RedirectToAction("Index");
            }
            tBL_SHIPMENT.Deleted = true;
            TBL_WS tBL_WS = db.TBL_WS.FirstOrDefault();
            TBL_CUSTOMER tBL_CUSTOMER = await db.TBL_CUSTOMER.Where(x => x.ID == tBL_SHIPMENT.Customer_ID).FirstOrDefaultAsync();
            var _Balance = tBL_CUSTOMER.Balance;
            var _WS = tBL_WS.Quantity;
            if (tBL_SHIPMENT.Item_ID == 1)
            {
                tBL_CUSTOMER.StockS += tBL_SHIPMENT.Quantity;
                if (tBL_SHIPMENT.Completed)
                {
                    tBL_WS.Quantity += Math.Round((tBL_SHIPMENT.Quantity / tBL_WS.EquationRate.Value), 4);
                    db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                    {
                        Note = " عمليه حذف اذن شحن رقم " + tBL_SHIPMENT.ID + " تضاف الى المخازن ",
                        Quantity = tBL_SHIPMENT.Quantity / tBL_WS.EquationRate.Value,
                        QBefore = _WS.ToString(),
                        QAfter = tBL_WS.Quantity.ToString(),
                        WS_ID = tBL_WS.ID,
                        TransType = "إضافة",
                        CreateDate = DateTime.Now,
                        Date = tBL_SHIPMENT.Date,
                        User_ID = User.Identity.GetUserId(),
                    });
                }
            }
            else if (tBL_SHIPMENT.Item_ID == 2)
            {
                tBL_CUSTOMER.StockL += tBL_SHIPMENT.Quantity;
                if (tBL_SHIPMENT.Completed)
                {
                    tBL_WS.Quantity += Math.Round(((tBL_SHIPMENT.Quantity * 2) / tBL_WS.EquationRate.Value), 4);
                    db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                    {
                        Note = " عمليه حذف اذن شحن رقم " + tBL_SHIPMENT.ID + " تضاف الى المخازن ",
                        Quantity = tBL_SHIPMENT.Quantity / tBL_WS.EquationRate.Value,
                        QBefore = _WS.ToString(),
                        QAfter = tBL_WS.Quantity.ToString(),
                        WS_ID = tBL_WS.ID,
                        TransType = "إضافة",
                        CreateDate = DateTime.Now,
                        Date = tBL_SHIPMENT.Date,
                        User_ID = User.Identity.GetUserId(),
                    });
                }
            }
            if (tBL_SHIPMENT.Completed)
            {
                tBL_CUSTOMER.Balance += tBL_SHIPMENT.TotalAmount.Value;
                db.TBL_CUSTOMERTRANSACTION.Add(new TBL_CUSTOMERTRANSACTION()
                {
                    ActionID = tBL_SHIPMENT.ID,
                    Quantity = tBL_SHIPMENT.TotalAmount.Value,
                    QBefore = _Balance,
                    QAfter = tBL_CUSTOMER.Balance,
                    Customer_ID = tBL_CUSTOMER.ID,
                    ActionType = true,
                    CreateDate = DateTime.Now,
                    Date = tBL_SHIPMENT.Date,
                    User_ID = User.Identity.GetUserId(),
                    Note = " عمليه حذف اذن شحن رقم " + tBL_SHIPMENT.ID + " تضاف الى حساب العميل " + tBL_CUSTOMER.Customer
                });
            }
            
            if (tBL_SHIPMENT.Invoice_ID != null)
            {
                db.TBL_INVOICES.Find(tBL_SHIPMENT.Invoice_ID).Deleted=true;
            }
            db.TBL_CUSTOMER.AddOrUpdate(tBL_CUSTOMER);
            db.TBL_WS.AddOrUpdate(tBL_WS);

            db.TBL_SHIPMENT.AddOrUpdate(tBL_SHIPMENT);
            await db.SaveChangesAsync();
            if (tBL_SHIPMENT.TBL_DAMAGE.Count > 0)
            {
                return RedirectToAction("Delete", "Damage", new { tBL_SHIPMENT.TBL_DAMAGE.FirstOrDefault().ID });
            }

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


        public ActionResult Report(int id, string type)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "Shipment.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<TBL_SHIPMENT> cm = new List<TBL_SHIPMENT>();
            TBL_SHIPMENT tBL_SHIPMENTS = db.TBL_SHIPMENT.Where(x => x.ID == id).Include(x=>x.TBL_ITEMS).FirstOrDefault();
            //if (tBL_SHIPMENTS.TBL_PORTS != null)
            //{
            //    cm.Add(new TBL_SalesReport()
            //    {
            //        ID = tBL_SHIPMENTS.ID.ToString(),
            //        Num = tBL_SHIPMENTS.ID.ToString(),
            //        Company = tBL_SHIPMENTS.TBL_XCOMPANY.Name,
            //        Date = tBL_SHIPMENTS.Date.ToString(),
            //        Delivery = tBL_SHIPMENTS.TBL_DELIVERYTYPE.Name,
            //        DeliveryPlace = tBL_SHIPMENTS.DeliveryPlace,
            //        Quantity = tBL_SHIPMENTS.Quantity.ToString(),
            //        Rate = tBL_SHIPMENTS.TBL_RATES.Name,
            //        Size = tBL_SHIPMENTS.TBL_Sizes.Name,
            //        WS = tBL_SHIPMENTS.TBL_WS.Name,
            //        Port = tBL_SHIPMENTS.TBL_PORTS.Name,
            //        IsSigned = !tBL_SHIPMENTS.Signed,
            //        UserName = tBL_SHIPMENTS.TBL_Users.Name,
            //        Note = tBL_SHIPMENTS.DeliveryPlace
            //    });
            //}
            //else
            //{
                cm.Add(new TBL_SHIPMENT()
                {
                    ID = tBL_SHIPMENTS.ID,
                    ActQuantity=tBL_SHIPMENTS.ActQuantity,
                    CarID =tBL_SHIPMENTS.CarID,
                    Driver=tBL_SHIPMENTS.Driver,
                    TotalAmount = tBL_SHIPMENTS.TotalAmount,
                    Date = tBL_SHIPMENTS.Date,
                    Quantity = tBL_SHIPMENTS.Quantity,
                    Completed = tBL_SHIPMENTS.Completed,
                    CreateDate = tBL_SHIPMENTS.CreateDate,
                    customerName = tBL_SHIPMENTS.TBL_CUSTOMER.Customer,
                    itemName = tBL_SHIPMENTS.TBL_ITEMS.Item,
                    dest = tBL_SHIPMENTS.TBL_CUSTOMER.street,
                    location = tBL_SHIPMENTS.TBL_CUSTOMER.country,


                });
            //}



            ReportDataSource rd = new ReportDataSource("DataSetShipment", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
        public ActionResult Invoice(int id, string type)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "Invoice.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<TBL_SHIPMENT> cm = new List<TBL_SHIPMENT>();
            TBL_INVOICES tBL_INVOICES = db.TBL_INVOICES.Find(id);
            List<TBL_SHIPMENT> tBL_SHIPMENTS = tBL_INVOICES.TBL_SHIPMENT.ToList();
            //List<TBL_SHIPMENT> tBL_SHIPMENTS = db.TBL_INVOICES.Where(x => x.ID == id).FirstOrDefault().TBL_SHIPMENT.ToList();
            if (tBL_INVOICES.Shipment_ID == 0)
            {
                cm.Add(new TBL_SHIPMENT()
                {
                    ID = id,
                    ActQuantity = tBL_SHIPMENTS.Sum(x => x.ActQuantity),
                    CarID = "",
                    Driver = "",
                    TotalAmount = tBL_SHIPMENTS.Sum(x => x.TotalAmount),
                    Date = tBL_INVOICES.CreateDate.Value.Date,
                    Quantity = tBL_SHIPMENTS.Sum(x => x.Quantity),
                    price = tBL_SHIPMENTS.FirstOrDefault().TBL_ITEMS.Price,
                    amount = tBL_SHIPMENTS.Sum(x => x.Quantity) * tBL_INVOICES.TBL_ITEMS.Price,
                    Completed = tBL_SHIPMENTS.FirstOrDefault().Completed,
                    CreateDate = tBL_INVOICES.CreateDate.Value,
                    customerName = tBL_INVOICES.TBL_CUSTOMER.Customer,
                    itemName = tBL_INVOICES.TBL_ITEMS.Item,
                    Customer_ID = tBL_INVOICES.Customer_ID,
                    Invoice_ID = tBL_INVOICES.ID,
                    location = tBL_INVOICES.TBL_CUSTOMER.country,
                    dest = tBL_INVOICES.TBL_CUSTOMER.street


                });
                foreach (TBL_EXTRAFEES tBL_EXTRAFEES in tBL_INVOICES.TBL_CUSTOMER.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_INVOICES.Item_ID))
                {
                    cm.Add(new TBL_SHIPMENT()
                    {
                        ID = id,
                        ActQuantity = tBL_SHIPMENTS.Sum(x => x.ActQuantity),
                        CarID = "",
                        Driver = "",
                        TotalAmount = tBL_SHIPMENTS.Sum(x => x.TotalAmount),
                        Date = tBL_INVOICES.CreateDate.Value.Date,
                        Quantity = tBL_SHIPMENTS.Sum(x => x.Quantity),
                        price = tBL_EXTRAFEES.Amount,
                        amount = tBL_SHIPMENTS.Sum(x => x.Quantity) * tBL_EXTRAFEES.Amount,
                        Completed = tBL_SHIPMENTS.FirstOrDefault().Completed,
                        CreateDate = tBL_INVOICES.CreateDate.Value,
                        customerName = tBL_INVOICES.TBL_CUSTOMER.Customer,
                        itemName = tBL_EXTRAFEES.ExtraFees,
                        location = tBL_INVOICES.TBL_CUSTOMER.country,
                        dest = tBL_INVOICES.TBL_CUSTOMER.street


                    });
                }
            }
            else
            {

                foreach (TBL_SHIPMENT tBL_SHIPMENT in tBL_SHIPMENTS)
                {
                    TBL_CUSTOMER _customer = tBL_SHIPMENT.TBL_CUSTOMER;
                    cm.Add(new TBL_SHIPMENT()
                    {
                        ID = tBL_SHIPMENT.ID,
                        ActQuantity = tBL_SHIPMENT.ActQuantity,
                        CarID = tBL_SHIPMENT.CarID,
                        Driver = tBL_SHIPMENT.Driver,
                        TotalAmount = tBL_SHIPMENT.TotalAmount,
                        Date = tBL_INVOICES.CreateDate.Value.Date,
                        Quantity = tBL_SHIPMENT.Quantity,
                        price = tBL_SHIPMENT.TBL_ITEMS.Price,
                        amount = tBL_SHIPMENT.Quantity * tBL_SHIPMENT.TBL_ITEMS.Price,
                        Completed = tBL_SHIPMENT.Completed,
                        CreateDate = tBL_INVOICES.CreateDate.Value,
                        customerName = tBL_SHIPMENT.TBL_CUSTOMER.Customer,
                        itemName = tBL_SHIPMENT.TBL_ITEMS.Item,
                        Customer_ID = _customer.ID,
                        Invoice_ID = tBL_INVOICES.ID,
                        location = tBL_INVOICES.TBL_CUSTOMER.country,
                        dest = tBL_INVOICES.TBL_CUSTOMER.street


                    });
                    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == tBL_SHIPMENT.Item_ID))
                    {
                        cm.Add(new TBL_SHIPMENT()
                        {
                            ID = tBL_SHIPMENT.ID,
                            ActQuantity = tBL_SHIPMENT.ActQuantity,
                            CarID = tBL_SHIPMENT.CarID,
                            Driver = tBL_SHIPMENT.Driver,
                            TotalAmount = tBL_SHIPMENT.TotalAmount,
                            Date = tBL_INVOICES.CreateDate.Value.Date,
                            Quantity = tBL_SHIPMENT.Quantity,
                            price = tBL_EXTRAFEES.Amount,
                            amount = tBL_SHIPMENT.Quantity * tBL_EXTRAFEES.Amount,
                            Completed = tBL_SHIPMENT.Completed,
                            CreateDate = tBL_INVOICES.CreateDate.Value,
                            customerName = tBL_SHIPMENT.TBL_CUSTOMER.Customer,
                            itemName = tBL_EXTRAFEES.ExtraFees,
                            location = tBL_INVOICES.TBL_CUSTOMER.country,
                            dest = tBL_INVOICES.TBL_CUSTOMER.street


                        });
                    }
                }
            } 
            
            //TBL_SHIPMENT tBL_SHIPMENTS = db.TBL_SHIPMENT.Where(x => x.ID == id).FirstOrDefault();
            //if (tBL_SHIPMENTS.TBL_PORTS != null)
            //{
            //    cm.Add(new TBL_SalesReport()
            //    {
            //        ID = tBL_SHIPMENTS.ID.ToString(),
            //        Num = tBL_SHIPMENTS.ID.ToString(),
            //        Company = tBL_SHIPMENTS.TBL_XCOMPANY.Name,
            //        Date = tBL_SHIPMENTS.Date.ToString(),
            //        Delivery = tBL_SHIPMENTS.TBL_DELIVERYTYPE.Name,
            //        DeliveryPlace = tBL_SHIPMENTS.DeliveryPlace,
            //        Quantity = tBL_SHIPMENTS.Quantity.ToString(),
            //        Rate = tBL_SHIPMENTS.TBL_RATES.Name,
            //        Size = tBL_SHIPMENTS.TBL_Sizes.Name,
            //        WS = tBL_SHIPMENTS.TBL_WS.Name,
            //        Port = tBL_SHIPMENTS.TBL_PORTS.Name,
            //        IsSigned = !tBL_SHIPMENTS.Signed,
            //        UserName = tBL_SHIPMENTS.TBL_Users.Name,
            //        Note = tBL_SHIPMENTS.DeliveryPlace
            //    });
            //}
            //else
            //{

            //}



            ReportDataSource rd = new ReportDataSource("DataSetShipment", cm);

            lr.SetBasePermissionsForSandboxAppDomain(AppDomain.CurrentDomain.PermissionSet.Copy());
            //lr.DataSources
            lr.DataSources.Add(rd);
            //lr.SetParameters(new ReportParameter[] {num,name,date,rate,delivery,DeliveryPlace });
            lr.Refresh();
            string reportType = type;
            string mimeType;
            string encoding;
            string fileNameExtension;



            string deviceInfo =

            "<DeviceInfo>" +
            "  <OutputFormat>" + type + "</OutputFormat>" +
            //"  <PageWidth>8.5in</PageWidth>" +
            //"  <PageHeight>11in</PageHeight>" +
            // "  <MarginTop>0.5in</MarginTop>" +
            // "  <MarginLeft>0.5in</MarginLeft>" +
            // "  <MarginRight>0.5in</MarginRight>" +
            // "  <MarginBottom>0.5in</MarginBottom>" +
            "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }
    }
}