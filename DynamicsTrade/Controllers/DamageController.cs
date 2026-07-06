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
using Microsoft.Reporting.WebForms;
using System.IO;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "User")]
    public class DamageController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Damage
        public async Task<ActionResult> Index(string from, string to)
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

            var tBL_DAMAGE = db.TBL_DAMAGE
                .Where(x => x.Deleted == false && DbFunctions.TruncateTime(x.CreateDate) >= fromDateCompare && DbFunctions.TruncateTime(x.CreateDate) <= toDateCompare)
                .OrderByDescending(x => x.ID)
                .Include(t => t.TBL_DAMAGETYPE).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER).Include(x => x.TBL_SHIPMENT);

            return View(await tBL_DAMAGE.ToListAsync());
        }

        // GET: Damage/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGE tBL_DAMAGE = await db.TBL_DAMAGE.FindAsync(id);
            if (tBL_DAMAGE == null)
            {
                return HttpNotFound();
            }
            return View(tBL_DAMAGE);
        }

        // GET: Damage/Create
        public ActionResult Create(long id)
        {
            TBL_SHIPMENT tBL_SHIPMENT = db .TBL_SHIPMENT.Find(id);
            if (tBL_SHIPMENT.Completed)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حفظ اذن الشحن ";
                return RedirectToAction("Index");
            }
            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage");
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            var cus = tBL_SHIPMENT.Customer_ID;
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER.Where(x=>x.ID==cus), "ID", "Customer");
            ViewBag.Shipment_ID = id;
            return View();
        }

        // POST: Damage/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,Note,Quantity,Customer_ID,DamageType_ID,Shipment_ID")] TBL_DAMAGE tBL_DAMAGE)
        {
            if (ModelState.IsValid)
            {
                TBL_SHIPMENT _SHIPMENT = db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault();
                var _price = db.TBL_ITEMS.Where(x => x.ID == _SHIPMENT.Item_ID).FirstOrDefaultAsync().Result.Price;
                var _customer = db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).AsNoTracking().FirstOrDefault();

                if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                {
                    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == _SHIPMENT.Item_ID))
                    {
                        _price += tBL_EXTRAFEES.Amount;
                    }
                }
                if (tBL_DAMAGE.DamageType_ID == 1)
                {
                    _SHIPMENT.ActQuantity -= tBL_DAMAGE.Quantity;
                    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _price;
                    if (_SHIPMENT.Item_ID == 1)
                    {
                        db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockS+= tBL_DAMAGE.Quantity;
                    }else if(_SHIPMENT.Item_ID == 2)
                    {
                        db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockL+= tBL_DAMAGE.Quantity;
                    }
                    db.TBL_SHIPMENT.AddOrUpdate(_SHIPMENT);
                }
                TBL_DAMAGETYPE _DAMAGETYPE = db.TBL_DAMAGETYPE.Where(x => x.ID == tBL_DAMAGE.DamageType_ID).FirstOrDefault();
                tBL_DAMAGE.Total = tBL_DAMAGE.Quantity * _DAMAGETYPE.Price;
                tBL_DAMAGE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGE.CreateDate = DateTime.Now;

                
                db.TBL_DAMAGE.Add(tBL_DAMAGE);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage", tBL_DAMAGE.DamageType_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_DAMAGE.Customer_ID);
            return View(tBL_DAMAGE);
        }

        // GET: Damage/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGE tBL_DAMAGE = await db.TBL_DAMAGE.FindAsync(id);
            if (tBL_DAMAGE == null)
            {
                return HttpNotFound();
            }
            if (tBL_DAMAGE.TBL_SHIPMENT.Completed)
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حفظ اذن الشحن ";
                return RedirectToAction("Index");
            }
            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage", tBL_DAMAGE.DamageType_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_DAMAGE.Customer_ID);
            return View(tBL_DAMAGE);
        }

        // POST: Damage/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Note,Quantity,Customer_ID,DamageType_ID,Shipment_ID")] TBL_DAMAGE tBL_DAMAGE)
        {
            if (ModelState.IsValid)
            {
                TBL_SHIPMENT _SHIPMENT = db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault();
                var _price = db.TBL_ITEMS.Where(x => x.ID == _SHIPMENT.Item_ID).FirstOrDefaultAsync().Result.Price;
                var _customer = db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).AsNoTracking().FirstOrDefault();

                if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
                {
                    foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == _SHIPMENT.Item_ID))
                    {
                        _price += tBL_EXTRAFEES.Amount;
                    }
                }
                
                TBL_DAMAGETYPE _DAMAGETYPE = db.TBL_DAMAGETYPE.Where(x => x.ID == tBL_DAMAGE.DamageType_ID).AsNoTracking().FirstOrDefault();
                TBL_DAMAGE _DAMAGE = db.TBL_DAMAGE.Where(x => x.ID == tBL_DAMAGE.ID).FirstOrDefault();
                if (_DAMAGE.Quantity != tBL_DAMAGE.Quantity)
                {
                    var Q = _DAMAGE.Quantity - tBL_DAMAGE.Quantity;
                    _SHIPMENT.ActQuantity += Q;
                    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _price;
                    if (_SHIPMENT.Item_ID == 1)
                    {
                        db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockS += -Q;
                    }
                    else if (_SHIPMENT.Item_ID == 2)
                    {
                        db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockL += -Q;
                    }
                    //db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault().ActQuantity += Q;

                }
                //else if (_DAMAGE.Quantity < tBL_DAMAGE.Quantity)
                //{
                //    var Q = tBL_DAMAGE.Quantity - _DAMAGE.Quantity;
                //    _SHIPMENT.ActQuantity -= Q;
                //    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _price;
                //    //db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault().ActQuantity -= Q;

                //}
                else
                {
                    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _price;
                }
                db.TBL_SHIPMENT.AddOrUpdate(_SHIPMENT);
                await db.SaveChangesAsync();
                tBL_DAMAGE.Total = tBL_DAMAGE.Quantity * _DAMAGETYPE.Price;
                tBL_DAMAGE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGE.CreateDate = DateTime.Now;
                db.TBL_DAMAGE.AddOrUpdate(tBL_DAMAGE);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage", tBL_DAMAGE.DamageType_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_DAMAGE.Customer_ID);
            return View(tBL_DAMAGE);
        }
        public ActionResult Report(int id, string type)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Reports"), "Damage.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
                lr.EnableHyperlinks = true;
            }
            else
            {
                return View("Index");
            }
            List<ReportModel> cm = new List<ReportModel>();
            TBL_DAMAGE tBL_DAMAGE = db.TBL_DAMAGE.Where(x => x.ID == id).Include(x => x.TBL_CUSTOMER).Include(t=>t.TBL_SHIPMENT).Include(e=>e.TBL_DAMAGETYPE).FirstOrDefault();
            
            cm.Add(new ReportModel()
            {
                ID = tBL_DAMAGE.ID.ToString(),
                Date = tBL_DAMAGE.CreateDate,
                Data = tBL_DAMAGE.TBL_CUSTOMER.Customer,
                Datal = tBL_DAMAGE.TBL_SHIPMENT.Driver,
                Datall = tBL_DAMAGE.TBL_SHIPMENT.CarID,
                Number = tBL_DAMAGE.TBL_SHIPMENT.ID.ToString(),
                Dec = tBL_DAMAGE.TBL_CUSTOMER.ID,
                Name = tBL_DAMAGE.TBL_DAMAGETYPE.Damage,
                Decl = tBL_DAMAGE.Quantity,
                Decll = tBL_DAMAGE.TBL_DAMAGETYPE.Price,
                Num = tBL_DAMAGE.Total



            });
            //}



            ReportDataSource rd = new ReportDataSource("DataSetReport", cm);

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
        // GET: Damage/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_DAMAGE tBL_DAMAGE = await db.TBL_DAMAGE.FindAsync(id);
            
            if (tBL_DAMAGE == null)
            {
                return HttpNotFound();
            }
            if (tBL_DAMAGE.TBL_SHIPMENT.Deleted==true || tBL_DAMAGE.TBL_SHIPMENT.Completed==false)
            {
                return View(tBL_DAMAGE);
            }
            else
            {
                TempData["Error"] = Resources.Resource.AreSorry;
                TempData["Message"] = "تم حفظ اذن الشحن ";
                return RedirectToAction("Index");
            }
        }

        // POST: Damage/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_DAMAGE tBL_DAMAGE = await db.TBL_DAMAGE.FindAsync(id);
            TBL_SHIPMENT _SHIPMENT = db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault();
            var _price = db.TBL_ITEMS.Where(x => x.ID == _SHIPMENT.Item_ID).FirstOrDefaultAsync().Result.Price;
            var _customer = db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).Include(x => x.TBL_CUSTOMERTYPE).Include(x => x.TBL_CUSTOMERTYPE.TBL_EXTRAFEES).AsNoTracking().FirstOrDefault();

            if (_customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Count() > 0)
            {
                foreach (TBL_EXTRAFEES tBL_EXTRAFEES in _customer.TBL_CUSTOMERTYPE.TBL_EXTRAFEES.Where(x => x.Item_ID == _SHIPMENT.Item_ID))
                {
                    _price += tBL_EXTRAFEES.Amount;
                }
            }
            if (tBL_DAMAGE.DamageType_ID == 1)
            {
                _SHIPMENT.ActQuantity += tBL_DAMAGE.Quantity;
                _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _price;
                db.TBL_SHIPMENT.AddOrUpdate(_SHIPMENT);
                if (_SHIPMENT.Item_ID == 1)
                {
                    db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockS -= tBL_DAMAGE.Quantity;
                }
                else if (_SHIPMENT.Item_ID == 2)
                {
                    db.TBL_CUSTOMER.Where(x => x.ID == _SHIPMENT.Customer_ID).FirstOrDefault().StockL -= tBL_DAMAGE.Quantity;
                }
                
            }
            tBL_DAMAGE.Deleted = true;
            db.TBL_DAMAGE.AddOrUpdate(tBL_DAMAGE);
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
