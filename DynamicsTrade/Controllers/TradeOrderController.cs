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
using System.IO;
using System.Data.Entity.Validation;
using Microsoft.AspNet.Identity;
using System.Data.Entity.Migrations;

namespace DynamicsTrade.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin")]
    public class TradeOrderController : Controller
    {
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        // GET: TradeOrder
        public async Task<ActionResult> Index()
        {
            return View(await db.TBL_TRADEORDER.Where(x=>x.CreateDate.Value.Year==DateTime.Now.Year).OrderByDescending(x=>x.ID).ToListAsync());
        }
        public async Task<ActionResult> update()
        {
            List<TBL_TRADEORDER>tBL_TRADEORDERs = db.TBL_TRADEORDER.ToList();
            foreach(TBL_TRADEORDER tBL_TRADEORDER in tBL_TRADEORDERs)
            {
                if (tBL_TRADEORDER.OrderType_ID == 1)
                {
                   tBL_TRADEORDER.FactoryUsedShare= db.TBL_INCOMINGGAS.Where(x=>x.Date.Month==tBL_TRADEORDER.Date.Month&&x.Date.Year==tBL_TRADEORDER.Date.Year).Sum(x=>x.Quantity);
                    tBL_TRADEORDER.CustomerUsedShareS = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_TRADEORDER.ID).Sum(x => x.QuantityS);
                    tBL_TRADEORDER.CustomerUsedShareL = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_TRADEORDER.ID).Sum(x => x.QuantityL);
                    db.TBL_TRADEORDER.AddOrUpdate(tBL_TRADEORDER);

                }else if (tBL_TRADEORDER.OrderType_ID == 2)
                {
                    tBL_TRADEORDER.CustomerUsedShareS = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_TRADEORDER.ID).Sum(x => x.QuantityS);
                    tBL_TRADEORDER.CustomerUsedShareL = db.TBL_CUSTOMERSHARE.Where(x => x.TradeOrder_ID == tBL_TRADEORDER.ID).Sum(x => x.QuantityL);
                    db.TBL_TRADEORDER.AddOrUpdate(tBL_TRADEORDER);
                }
            }
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        // GET: TradeOrder/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_TRADEORDER tBL_TRADEORDER = await db.TBL_TRADEORDER.FindAsync(id);
            if (tBL_TRADEORDER == null)
            {
                return HttpNotFound();
            }
            return View(tBL_TRADEORDER);
        }

        // GET: TradeOrder/Create
        public ActionResult Create()
        {
            ViewBag.OrderType_ID = new SelectList(db.TBL_TRADEORDERTYPE, "ID", "TOType");
            return View();
        }

        // POST: TradeOrder/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "ID,OrderType_ID,Date,CustomerShareS,CustomerShareL,FactoryShare,Archive,ImageFile")] TBL_TRADEORDER tBL_TRADEORDER)
        {
            if (ModelState.IsValid)
            {
                string FileName = Path.GetFileNameWithoutExtension(tBL_TRADEORDER.ImageFile.FileName);
                string FileExtension = Path.GetExtension(tBL_TRADEORDER.ImageFile.FileName);
                string imagesPath = HttpContext.Server.MapPath("~/Images/TradeOrder");
                string orderType = db.TBL_TRADEORDERTYPE.Where(x=>x.ID==tBL_TRADEORDER.OrderType_ID).AsNoTracking().FirstOrDefault().TOType;
                FileName = DateTime.Now.ToString("yyyyMMdd")+DateTime.Now.Hour+DateTime.Now.Minute+DateTime.Now.Second + "-"+orderType+"-" + FileName.Trim() + FileExtension;
                string imagesURL = imagesPath +"\\" + FileName;
                tBL_TRADEORDER.Archive =  FileName;
                tBL_TRADEORDER.ImageFile.SaveAs(imagesURL);
                tBL_TRADEORDER.Data = orderType +"  -  "+ DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("ar-EG")) + "  -  " + DateTime.Now.Year.ToString() ;
                tBL_TRADEORDER.CustomerUsedShareS = 0;
                tBL_TRADEORDER.CustomerUsedShareL = 0;
                tBL_TRADEORDER.FactoryUsedShare = 0;
                tBL_TRADEORDER.User_ID = User.Identity.GetUserId();
                tBL_TRADEORDER.CreateDate = DateTime.Now;
                //db.TBL_WS.FirstOrDefault().Quantity +=tBL_TRADEORDER.FactoryShare;
                db.TBL_TRADEORDER.Add(tBL_TRADEORDER);
                
                try
                {
                    var tt = GetMimeTypes()[FileExtension];
                    
                }
                catch(Exception e)
                {

                    ViewBag.Error = "صيغه الملف غير مسموحه";
                    ViewBag.OrderType_ID = new SelectList(db.TBL_TRADEORDERTYPE, "ID", "TOType");
                    return View(tBL_TRADEORDER);
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.OrderType_ID = new SelectList(db.TBL_TRADEORDERTYPE, "ID", "TOType");
            return View(tBL_TRADEORDER);
        }

        public FileResult GetTradeOrder(string url)
        {
            string imagesPath = HttpContext.Server.MapPath("~/Images/TradeOrder");
            string ReportURL = imagesPath +"\\"+ url;
            byte[] FileBytes = System.IO.File.ReadAllBytes(ReportURL);
            var ext = Path.GetExtension(ReportURL).ToLowerInvariant();
            return File(FileBytes, GetMimeTypes()[ext]);
        }
        private Dictionary<string, string> GetMimeTypes()
        {
            return new Dictionary<string, string>
        {
            {".txt", "text/plain"},
            {".pdf", "application/pdf"},
            {".doc", "application/msword"},
            {".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
            {".png", "image/png"},
            {".tif", "image/tiff"},
            {".tiff", "image/tiff"},
            {".jpg", "image/jpeg"}
            
        };
        }
        // GET: TradeOrder/Edit/5
        public async Task<ActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_TRADEORDER tBL_TRADEORDER = await db.TBL_TRADEORDER.FindAsync(id);
            if (tBL_TRADEORDER == null)
            {
                return HttpNotFound();
            }
            ViewBag.OrderType_ID = new SelectList(db.TBL_TRADEORDERTYPE, "ID", "TOType");

            return View(tBL_TRADEORDER);
        }

        // POST: TradeOrder/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "ID,Data,OrderType_ID,Date,CustomerShareS,CustomerShareL,FactoryShare,Archive,FactoryUsedShare,CustomerUsedShareS,CustomerUsedShareL")] TBL_TRADEORDER tBL_TRADEORDER)
        {
            if (ModelState.IsValid)
            {
                tBL_TRADEORDER.User_ID = User.Identity.GetUserId();
                tBL_TRADEORDER.CreateDate = DateTime.Now;
                db.Entry(tBL_TRADEORDER).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(tBL_TRADEORDER);
        }

        // GET: TradeOrder/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TBL_TRADEORDER tBL_TRADEORDER = await db.TBL_TRADEORDER.FindAsync(id);
            if (tBL_TRADEORDER == null)
            {
                return HttpNotFound();
            }
            return View(tBL_TRADEORDER);
        }

        // POST: TradeOrder/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            TBL_TRADEORDER tBL_TRADEORDER = await db.TBL_TRADEORDER.FindAsync(id);
            db.TBL_TRADEORDER.Remove(tBL_TRADEORDER);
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
