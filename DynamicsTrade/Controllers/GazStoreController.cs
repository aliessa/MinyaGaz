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
    public class GazStoreController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: GazStore
        public async Task<ActionResult> Index()
        {
            var tBL_GazStore = db.TBL_GazStore.Include(t => t.TBL_Temperature).Include(t => t.TBL_Temperature1).Include(t => t.TBL_Temperature2);
            return View(await tBL_GazStore.ToListAsync());
        }

        // GET: GazStore/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_GazStore tBL_GazStore = await db.TBL_GazStore.FindAsync(id);
            if (tBL_GazStore == null)
            {
                return HttpNotFound();
            }
            return View(tBL_GazStore);
        }

        // GET: GazStore/Create
        public ActionResult Create()
        {
            ViewBag.TemperatureX = new SelectList(db.TBL_Temperature, "ID", "ID");
            ViewBag.TemperatureY = new SelectList(db.TBL_Temperature, "ID", "ID");
            ViewBag.TemperatureZ = new SelectList(db.TBL_Temperature, "ID", "ID");
            return View();
        }

        // POST: GazStore/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<ActionResult> Create([Bind(Include = "ID,Date,Note,TankTotal,TankReadX,PressureX,TemperatureX,LeqM2X,LeqTonX,GazQuantityX,TotalX,TankReadY,PressureY,TemperatureY,LeqM2Y,LeqTonY,GazQuantityY,TotalY,TankReadZ,PressureZ,TemperatureZ,LeqM2Z,LeqTonZ,GazQuantityZ,TotalZ,Total,WSQuantity,DiffQuantity,Diffpercent")] TBL_GazStore tBL_GazStore)
        public async Task<ActionResult> Create([Bind(Include = "ID,TankReadX,PressureX,TemperatureX,TankReadY,PressureY,TemperatureY,TankReadZ,PressureZ,TemperatureZ")] TBL_GazStore tBL_GazStore)
        {
            if (ModelState.IsValid)
            {
                if(tBL_GazStore.TemperatureX == 0 || tBL_GazStore.TemperatureY == 0 || tBL_GazStore.TemperatureZ == 0)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                tBL_GazStore.TankTotal = 120;
                tBL_GazStore.TBL_Temperature=db.TBL_Temperature.Where(x=>x.ID==tBL_GazStore.TemperatureX).FirstOrDefault();
                tBL_GazStore.TBL_Temperature1=db.TBL_Temperature.Where(x=>x.ID==tBL_GazStore.TemperatureY).FirstOrDefault();
                tBL_GazStore.TBL_Temperature2=db.TBL_Temperature.Where(x=>x.ID==tBL_GazStore.TemperatureZ).FirstOrDefault();


                tBL_GazStore.LeqM2X = (tBL_GazStore.TankReadX * tBL_GazStore.TankTotal) / 100;
                tBL_GazStore.LeqTonX = tBL_GazStore.LeqM2X *(decimal) 0.55 * tBL_GazStore.TBL_Temperature.NumVar;
                tBL_GazStore.GazQuantityX = decimal.Round((((tBL_GazStore.TankTotal - tBL_GazStore.LeqM2X) * (tBL_GazStore.PressureX + 1) * 57)
                    /((decimal)84.5*(tBL_GazStore.TemperatureX+273))).Value,5);

                tBL_GazStore.TotalX = tBL_GazStore.LeqTonX + tBL_GazStore.GazQuantityX;



                tBL_GazStore.LeqM2Y = (tBL_GazStore.TankReadY * tBL_GazStore.TankTotal) / 100;
                tBL_GazStore.LeqTonY = tBL_GazStore.LeqM2Y * (decimal)0.55 * tBL_GazStore.TBL_Temperature1.NumVar;
                tBL_GazStore.GazQuantityY =
                    decimal.Round((((tBL_GazStore.TankTotal - tBL_GazStore.LeqM2Y) * (tBL_GazStore.PressureY + 1) * 57)
                    / ((decimal)84.5 * (tBL_GazStore.TemperatureY + 273))).Value,5);

                tBL_GazStore.TotalY = tBL_GazStore.LeqTonY + tBL_GazStore.GazQuantityY;



                tBL_GazStore.LeqM2Z = (tBL_GazStore.TankReadZ * tBL_GazStore.TankTotal) / 100;
                tBL_GazStore.LeqTonZ = tBL_GazStore.LeqM2Z * (decimal)0.55 * tBL_GazStore.TBL_Temperature2.NumVar;
                tBL_GazStore.GazQuantityZ = decimal.Round((
                    ((tBL_GazStore.TankTotal - tBL_GazStore.LeqM2Z) * (tBL_GazStore.PressureZ + 1) * 57)
                    / ((decimal)84.5 * (tBL_GazStore.TemperatureZ + 273))).Value,5);

                tBL_GazStore.TotalZ = tBL_GazStore.LeqTonZ + tBL_GazStore.GazQuantityZ;


                tBL_GazStore.Total = tBL_GazStore.TotalX + tBL_GazStore.TotalY + tBL_GazStore.TotalZ;
                tBL_GazStore.Date = DateTime.Now;
                tBL_GazStore.WSQuantity = db.TBL_WS.FirstOrDefault().Quantity;
                tBL_GazStore.DiffQuantity = tBL_GazStore.Total - tBL_GazStore.WSQuantity;
                tBL_GazStore.Diffpercent = (tBL_GazStore.DiffQuantity / tBL_GazStore.Total)*100;
                var SalesS = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 1 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(DateTime.Now)).Sum(x => x.ActQuantity);
                var SalesL = db.TBL_SHIPMENT.Where(x => x.Completed && x.Deleted == false && x.Item_ID == 2 && DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(DateTime.Now)).Sum(x => x.ActQuantity);
                var EntagGas = (SalesS + SalesL * 2) / db.TBL_WS.FirstOrDefault().EquationRate;
                decimal IncamingGaz = 0 ;
                if (db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(DateTime.Now)).Count() > 0)
                IncamingGaz = db.TBL_INCOMINGGAS.Where(x => DbFunctions.TruncateTime(x.Date) == DbFunctions.TruncateTime(DateTime.Now)).Sum(x => x.Quantity);
                var Q = (tBL_GazStore.Total + IncamingGaz - EntagGas).Value;
                var B = db.TBL_WS.FirstOrDefault().Quantity;
                db.TBL_WS.FirstOrDefault().Quantity = Q;
                //db.TBL_WSTRANCACTION.Add(new TBL_WSTRANCACTION()
                //{
                //    Note = " عمليه إدخال معادلة الغاز " ,
                //    Quantity = Math.Round(Q, 4),
                //    QBefore = B.ToString(),
                //    QAfter = db.TBL_WS.FirstOrDefault().Quantity.ToString(),
                //    WS_ID = db.TBL_WS.FirstOrDefault().ID,
                //    TransType = "تعديل",
                //    CreateDate = DateTime.Now,
                //    Date = tBL_GazStore.Date.Value,
                //    User_ID = User.Identity.GetUserId(),
                //});
                db.TBL_GazStore.Add(tBL_GazStore);
                try { 
                    await db.SaveChangesAsync();
                }catch(Exception ex)
                {

                }
                

                return RedirectToAction("Index");
            }

            ViewBag.TemperatureX = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureX);
            ViewBag.TemperatureY = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureY);
            ViewBag.TemperatureZ = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureZ);
            return View(tBL_GazStore);
        }

        // GET: GazStore/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_GazStore tBL_GazStore = await db.TBL_GazStore.FindAsync(id);
            if (tBL_GazStore == null)
            {
                return HttpNotFound();
            }
            ViewBag.TemperatureX = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureX);
            ViewBag.TemperatureY = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureY);
            ViewBag.TemperatureZ = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureZ);
            return View(tBL_GazStore);
        }

        // POST: GazStore/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Date,Note,TankTotal,TankReadX,PressureX,TemperatureX,LeqM2X,LeqTonX,GazQuantityX,TotalX,TankReadY,PressureY,TemperatureY,LeqM2Y,LeqTonY,GazQuantityY,TotalY,TankReadZ,PressureZ,TemperatureZ,LeqM2Z,LeqTonZ,GazQuantityZ,TotalZ,Total,WSQuantity,DiffQuantity,Diffpercent")] TBL_GazStore tBL_GazStore)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tBL_GazStore).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.TemperatureX = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureX);
            ViewBag.TemperatureY = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureY);
            ViewBag.TemperatureZ = new SelectList(db.TBL_Temperature, "ID", "ID", tBL_GazStore.TemperatureZ);
            return View(tBL_GazStore);
        }

        // GET: GazStore/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_GazStore tBL_GazStore = await db.TBL_GazStore.FindAsync(id);
            if (tBL_GazStore == null)
            {
                return HttpNotFound();
            }
            return View(tBL_GazStore);
        }

        // POST: GazStore/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_GazStore tBL_GazStore = await db.TBL_GazStore.FindAsync(id);
            db.TBL_GazStore.Remove(tBL_GazStore);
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
