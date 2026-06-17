using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Day_2_GEEKED_ON_INCUABION_ACTIVITY.Models;

namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY.Controllers
{
    public class SubscribersController : Controller
    {
        private MoviesContext db = new MoviesContext();

        // GET: Subscribers
        public ActionResult Index()
        {
            var subscribers = db.Subscribers.Include(s => s.Package);
            return View(subscribers.ToList());
        }

        // GET: Subscribers/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // GET: Subscribers/Create
        public ActionResult Create()
        {
            ViewBag.Package_ID = new SelectList(db.packages, "Package_ID", "Package_Name");
            return View();
        }

        // POST: Subscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Subscriber_ID,Subscriber_Name,Subscriber_Email,MonthsSubscribed,SubscripntionFee,Package_ID")] Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                

                db.Subscribers.Add(subscriber);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Package_ID = new SelectList(db.packages, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // GET: Subscribers/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            ViewBag.Package_ID = new SelectList(db.packages, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // POST: Subscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Subscriber_ID,Subscriber_Name,Subscriber_Email,MonthsSubscribed,SubscripntionFee,Package_ID")] Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subscriber).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Package_ID = new SelectList(db.packages, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // GET: Subscribers/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // POST: Subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Subscriber subscriber = db.Subscribers.Find(id);
            db.Subscribers.Remove(subscriber);
            db.SaveChanges();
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
