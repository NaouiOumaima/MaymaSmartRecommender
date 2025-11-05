using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaymaSmartRecommender.Controllers
{
    public class ParfumController : Controller
    {
        // GET: ParfumController
        public ActionResult Index()
        {
            return View();
        }

        // GET: ParfumController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ParfumController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ParfumController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ParfumController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ParfumController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ParfumController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ParfumController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
