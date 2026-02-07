using ERPSystem.DAL;
using ERPSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystem.Controllers
{
    public class BOMController : Controller
    {
        private readonly BOMDAL _bomDal;
        private readonly ProductDAL _productDal;

        public BOMController(DbHelper db)
        {
            _bomDal = new BOMDAL(db);
            _productDal = new ProductDAL(db);
        }

        // PRODUCT → BOM PAGE
        public IActionResult Index(string productId)
        {
            var product = _productDal.GetById(productId);     // 🔥 auto product
            var bomItems = _bomDal.GetByProduct(productId);   // 🔥 product BOM only

            ViewBag.Product = product;   // for header auto-fill
            return View(bomItems);
        }

        // CREATE BOM ITEM (AUTO-FILL PRODUCT)
        [HttpGet]
        public IActionResult Create(string productId)
        {
            var product = _productDal.GetById(productId);  // 🔥 auto product

            ViewBag.Product = product;   // for header + hidden fields
            return View();
        }

        [HttpPost]
        public IActionResult Create(BOM b)
        {
            _bomDal.Insert(b);
            return RedirectToAction("Index", new { productId = b.ProductID });
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var bom = _bomDal.GetById(id);
            var product = _productDal.GetById(bom.ProductID);

            ViewBag.Product = product;   // 🔥 auto-fill again
            return View(bom);
        }

        [HttpPost]
        public IActionResult Edit(BOM b)
        {
            _bomDal.Update(b);
            return RedirectToAction("Index", new { productId = b.ProductID });
        }
    }

}
