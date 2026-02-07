using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;
using System.Collections.Generic;

namespace ERPSystem.Controllers
{
    public class ItemDataController : Controller
    {
        private readonly ItemDataDAL _dal;
        private readonly BOMDAL _bomDal;

        public ItemDataController(DbHelper db)
        {
            _dal = new ItemDataDAL(db);
            _bomDal = new BOMDAL(db);
        }

        // ============================
        // NORMAL ITEMDATA FLOW
        // ============================

        public IActionResult Index()
        {
            var list = _dal.GetAllItemdata() ?? new List<ItemData>();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ItemData item)
        {
            if (item == null)
                return View();

            _dal.InsertItemdata(item);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index");

            var item = _dal.GetByItemCode(id);

            if (item == null)
                return RedirectToAction("Index");

            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(ItemData item)
        {
            if (item == null)
                return RedirectToAction("Index");

            _dal.UpdateItemdata(item);
            return RedirectToAction("Index");
        }

        // =====================================================
        // SELECT ITEMS FOR BOM (FROM BOM INDEX -> ITEMDATA)
        // =====================================================

        [HttpGet]
        public IActionResult SelectForBOM(string productId, string modelNo)
        {
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(modelNo))
                return RedirectToAction("Index", "Product");

            var items = _dal.GetAllItemdata() ?? new List<ItemData>();

            ViewBag.ProductID = productId;
            ViewBag.ModelNo = modelNo;

            return View("SelectForBOM", items);
        }

        // =====================================================
        // ADD SELECTED ITEMS TO BOM
        // =====================================================

        [HttpPost]
        public IActionResult AddToBOM(string productId, string modelNo, List<string> itemcodes)
        {
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(modelNo))
                return RedirectToAction("Index", "Product");

            if (itemcodes != null && itemcodes.Count > 0)
            {
                foreach (var code in itemcodes)
                {
                    if (string.IsNullOrEmpty(code))
                        continue;

                    var item = _dal.GetByItemCode(code);

                    if (item == null)
                        continue;

                    BOM b = new BOM
                    {
                        ProductID = productId,
                        ModelNo = modelNo,
                        ItemCode = item.itemcode ?? "",
                        ItemName = item.itemname ?? "",
                        Qty = 1,
                        Description = item.itemdata ?? ""
                    };

                    _bomDal.Insert(b);
                }
            }

            return RedirectToAction("Index", "BOM", new { productId = productId });
        }

        // =====================================================
        // CREATE ITEM FROM BOM PAGE
        // =====================================================

        [HttpGet]
        public IActionResult CreateFromBOM(string productId, string modelNo)
        {
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(modelNo))
                return RedirectToAction("Index", "Product");

            ViewBag.ProductID = productId;
            ViewBag.ModelNo = modelNo;

            return View();
        }

        [HttpPost]
        public IActionResult CreateFromBOM(ItemData item, string productId, string modelNo)
        {
            if (item != null)
                _dal.InsertItemdata(item);

            return RedirectToAction("SelectForBOM",
                new { productId = productId, modelNo = modelNo });
        }

        // =====================================================
        // EDIT ITEM FROM BOM PAGE
        // =====================================================

        [HttpGet]
        public IActionResult EditFromBOM(string id, string productId, string modelNo)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("SelectForBOM", new { productId, modelNo });

            var item = _dal.GetByItemCode(id);

            if (item == null)
                return RedirectToAction("SelectForBOM", new { productId, modelNo });

            ViewBag.ProductID = productId;
            ViewBag.ModelNo = modelNo;

            return View(item);
        }

        [HttpPost]
        public IActionResult EditFromBOM(ItemData item, string productId, string modelNo)
        {
            if (item != null)
                _dal.UpdateItemdata(item);

            return RedirectToAction("SelectForBOM",
                new { productId = productId, modelNo = modelNo });
        }
    }
}
