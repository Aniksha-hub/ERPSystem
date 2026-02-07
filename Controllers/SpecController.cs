using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;

namespace ERPSystem.Controllers
{
    public class SpecController : Controller
    {
        private readonly SpecDAL _dal;

        // ✅ SAME PATTERN AS ItemDataController
        public SpecController(DbHelper db)
        {
            _dal = new SpecDAL(db);
        }

        // ============================
        // INDEX – LIST SPECS BY ITEM
        // ============================
        public IActionResult Index(string itemCode, string itemName)
        {
            if (string.IsNullOrEmpty(itemCode))
                return RedirectToAction("Index", "ItemData");

            ViewBag.ItemCode = itemCode;
            ViewBag.ItemName = itemName;

            var list = _dal.GetByItemCode(itemCode);
            return View(list);
        }

        // ============================
        // CREATE – GET
        // ============================
        [HttpGet]
        public IActionResult Create(string itemCode, string itemName)
        {
            if (string.IsNullOrEmpty(itemCode))
                return RedirectToAction("Index", "ItemData");

            ViewBag.ItemCode = itemCode;
            ViewBag.ItemName = itemName;
            return View();
        }

        // ============================
        // CREATE – POST
        // ============================
        [HttpPost]
        public IActionResult Create(Spec spec)
        {
            if (spec == null)
                return RedirectToAction("Index", "ItemData");

            _dal.InsertSpec(spec);

            return RedirectToAction("Index",
                new { itemCode = spec.ItemCode, itemName = spec.ItemName });
        }

        // ============================
        // EDIT – GET
        // ============================
        [HttpGet]
        public IActionResult Edit(string itemCode, string specId)
        {
            if (string.IsNullOrEmpty(itemCode) || string.IsNullOrEmpty(specId))
                return RedirectToAction("Index", "ItemData");

            var spec = _dal.GetById(itemCode, specId);

            if (spec == null)
                return RedirectToAction("Index",
                    new { itemCode = itemCode });

            return View(spec);
        }

        // ============================
        // EDIT – POST
        // ============================
        [HttpPost]
        public IActionResult Edit(Spec spec)
        {
            if (spec == null)
                return RedirectToAction("Index", "ItemData");

            _dal.UpdateSpec(spec);

            return RedirectToAction("Index",
                new { itemCode = spec.ItemCode, itemName = spec.ItemName });
        }
    }
}
