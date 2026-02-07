using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;
using System.Collections.Generic;

namespace ERPSystem.Controllers
{
    public class GRNController : Controller
    {
        private readonly GRNDAL _dal;

        public GRNController(DbHelper db)
        {
            _dal = new GRNDAL(db);
        }

        public IActionResult Index()
        {
            var list = _dal.GetAll() ?? new List<GRN>();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(GRN g)
        {
            if (g == null) return View();

            _dal.Insert(g);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var grn = _dal.GetById(id);
            if (grn == null) return RedirectToAction("Index");

            return View(grn);
        }

        [HttpPost]
        public IActionResult Edit(GRN g)
        {
            if (g == null) return RedirectToAction("Index");

            _dal.Update(g);
            return RedirectToAction("Index");
        }
    }
}
