using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;
using System.Collections.Generic;

namespace ERPSystem.Controllers
{
    public class TransSpecController : Controller
    {
        private readonly TransSpecDataDAL _dal;

        public TransSpecController(DbHelper db)
        {
            _dal = new TransSpecDataDAL(db);
        }

        public IActionResult Index(int stockId, string itemcode)
        {
            if (string.IsNullOrEmpty(itemcode))
                return RedirectToAction("Index", "ItemMaster");

            ViewBag.StockID = stockId;
            ViewBag.Itemcode = itemcode;

            var list = _dal.GetByStock(stockId, itemcode);
            return View(list);
        }

        public IActionResult Create(int stockId, string itemcode)
        {
            ViewBag.StockID = stockId;
            ViewBag.Itemcode = itemcode;
            return View();
        }

        [HttpPost]
        public IActionResult Create(TransSpecData t)
        {
            _dal.Insert(t);
            return RedirectToAction("Index",
                new { stockId = t.StockID, itemcode = t.Itemcode });
        }

        public IActionResult Edit(int stockId, string specid, string itemcode)
        {
            var spec = _dal.GetById(stockId, specid, itemcode);
            return View(spec);
        }

        [HttpPost]
        public IActionResult Edit(TransSpecData t)
        {
            _dal.Update(t);
            return RedirectToAction("Index",
                new { stockId = t.StockID, itemcode = t.Itemcode });
        }
    }
}
