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
    public class DamageController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: Damage
        public async Task<ActionResult> Index()
        {
            var tBL_DAMAGE = db.TBL_DAMAGE.Include(t => t.TBL_DAMAGETYPE).Include(t => t.AspNetUser).Include(t => t.TBL_CUSTOMER).Include(x=>x.TBL_SHIPMENT);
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
            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage");
            //ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email");
            var cus = db.TBL_SHIPMENT.Find(id).Customer_ID;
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
                TBL_DAMAGETYPE _DAMAGETYPE = db.TBL_DAMAGETYPE.Where(x => x.ID == tBL_DAMAGE.DamageType_ID).FirstOrDefault();
                tBL_DAMAGE.Total = tBL_DAMAGE.Quantity * _DAMAGETYPE.Price;
                tBL_DAMAGE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGE.CreateDate = DateTime.Now;
                if (tBL_DAMAGE.DamageType_ID == 1)
                {
                db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault().ActQuantity -= tBL_DAMAGE.Quantity;
                }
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
                TBL_DAMAGETYPE _DAMAGETYPE = db.TBL_DAMAGETYPE.Where(x => x.ID == tBL_DAMAGE.DamageType_ID).FirstOrDefault();
                TBL_DAMAGE _DAMAGE = db.TBL_DAMAGE.Where(x => x.ID == tBL_DAMAGE.ID).FirstOrDefault();
                TBL_SHIPMENT _SHIPMENT = db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault();
                TBL_ITEMS _ITEMS = db.TBL_ITEMS.Where(x => x.ID == _SHIPMENT.Item_ID).FirstOrDefault();
                if (_DAMAGE.Quantity > tBL_DAMAGE.Quantity)
                {
                    var Q = _DAMAGE.Quantity - tBL_DAMAGE.Quantity;
                    _SHIPMENT.ActQuantity += Q;
                    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _ITEMS.Price;
                    //db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault().ActQuantity += Q;

                }
                else if (_DAMAGE.Quantity < tBL_DAMAGE.Quantity)
                {
                    var Q = tBL_DAMAGE.Quantity - _DAMAGE.Quantity;
                    _SHIPMENT.ActQuantity -= Q;
                    _SHIPMENT.TotalAmount = _SHIPMENT.ActQuantity * _ITEMS.Price;
                    //db.TBL_SHIPMENT.Where(x => x.ID == tBL_DAMAGE.Shipment_ID).FirstOrDefault().ActQuantity -= Q;

                }
                db.TBL_SHIPMENT.AddOrUpdate(_SHIPMENT);
                await db.SaveChangesAsync();
                tBL_DAMAGE.Total = tBL_DAMAGE.Quantity * _DAMAGETYPE.Price;
                tBL_DAMAGE.User_ID = User.Identity.GetUserId();
                tBL_DAMAGE.CreateDate = DateTime.Now;
                db.Entry(tBL_DAMAGE).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.DamageType_ID = new SelectList(db.TBL_DAMAGETYPE, "ID", "Damage", tBL_DAMAGE.DamageType_ID);
            ViewBag.User_ID = new SelectList(db.AspNetUsers, "Id", "Email", tBL_DAMAGE.User_ID);
            ViewBag.Customer_ID = new SelectList(db.TBL_CUSTOMER, "ID", "Customer", tBL_DAMAGE.Customer_ID);
            return View(tBL_DAMAGE);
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
            return View(tBL_DAMAGE);
        }

        // POST: Damage/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_DAMAGE tBL_DAMAGE = await db.TBL_DAMAGE.FindAsync(id);
            db.TBL_DAMAGE.Remove(tBL_DAMAGE);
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
