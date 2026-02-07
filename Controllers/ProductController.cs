using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;

namespace ERPSystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductDAL _dal;

        public ProductController(DbHelper db)
        {
            _dal = new ProductDAL(db);
        }

        // LIST
        public IActionResult Index()
        {
            var list = _dal.GetAll();
            return View(list);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product p)
        {
            _dal.Insert(p);
            return RedirectToAction("Index");
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(string id)
        {
            var product = _dal.GetById(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product p)
        {
            _dal.Update(p);
            return RedirectToAction("Index");
        }
    }
}
