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
using Microsoft.AspNet.Identity.Owin;

namespace DynamicsTrade.Controllers
{
    [Authorize(Roles = "SystemAdmin")]
    public class UsersController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        private DynamicsTradeEntities db = new DynamicsTradeEntities();

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }
        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }
        //
        // GET: /Manage/SetPassword
        public ActionResult SetPassword(string UserId)
        {
            if (UserId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ViewBag.UserId = UserId;
            return View();
        }

        //
        // POST: /Manage/SetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SetPassword(SetPasswordViewModel model,String userId)
        {
            if (ModelState.IsValid)
            {
                var resultt = await UserManager.RemovePasswordAsync(userId);
                if (resultt.Succeeded)
                {

                    var result = await UserManager.AddPasswordAsync(userId, model.NewPassword);
                    if (result.Succeeded)
                    {
                        //var user = await UserManager.FindByIdAsync(userId);
                        //if (user != null)
                        //{
                        //    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        //}
                        return RedirectToAction("Index");
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public ActionResult SetRoll(string UserId)
        {
            if (UserId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ViewBag.UserId = UserId;
            ViewBag.Rolls = new SelectList(db.AspNetRoles, "Name", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SetRoll(string Rolls, String userId)
        {

            if (ModelState.IsValid)
            {
                //var resultt = await UserManager.RemovePasswordAsync(userId);
                //if (resultt.Succeeded)
                //{

                    var result = await UserManager.AddToRoleAsync(userId, Rolls);
                    if (result.Succeeded)
                    {
                        //var user = await UserManager.FindByIdAsync(userId);
                        //if (user != null)
                        //{
                        //    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        //}
                        
                        return RedirectToAction("roll", new { UserId=userId });
                }
                else
                {
                    ViewBag.error = result.Errors.First();
                    ViewBag.UserId = userId;
                    ViewBag.Rolls = new SelectList(db.AspNetRoles, "Id", "Name");
                    return View();
                }
                //}
            }
            
            ViewBag.UserId = userId;
            ViewBag.Rolls = new SelectList(db.AspNetRoles, "Id", "Name");
            return View();
        }
        public ActionResult RemoveRoll(string UserId, string Rolls)
        {
            if (UserId == null||Rolls == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var result =  UserManager.RemoveFromRole(UserId, Rolls);

            return RedirectToAction("Roll", new { userId =UserId});
        }
        
        // GET: Users
        public async Task<ActionResult> Index()
        {
            return View(await db.AspNetUsers.ToListAsync());
        }
        public async Task<ActionResult> Roll(string userId)
        {
            ViewBag.UserId = userId;
            return View(await UserManager.GetRolesAsync(userId));
        }
        // GET: Users/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            if (aspNetUser == null)
            {
                return HttpNotFound();
            }
            return View(aspNetUser);
        }

        // GET: Users/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEndDateUtc,LockoutEnabled,AccessFailedCount,UserName")] AspNetUser aspNetUser)
        {
            if (ModelState.IsValid)
            {
                db.AspNetUsers.Add(aspNetUser);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(aspNetUser);
        }

        // GET: Users/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            if (aspNetUser == null)
            {
                return HttpNotFound();
            }
            
            return View(aspNetUser);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEndDateUtc,LockoutEnabled,AccessFailedCount,UserName")] AspNetUser aspNetUser)
        {
            if (ModelState.IsValid)
            {
                db.Entry(aspNetUser).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(aspNetUser);
        }

        // GET: Users/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            if (aspNetUser == null)
            {
                return HttpNotFound();
            }
            return View(aspNetUser);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            AspNetUser aspNetUser = await db.AspNetUsers.FindAsync(id);
            db.AspNetUsers.Remove(aspNetUser);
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
