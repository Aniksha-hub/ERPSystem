using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;

namespace ERPSystem.Controllers
{
    public class SalespersonController : Controller
    {
        private readonly SalespersonDAL _dal;

        public SalespersonController(DbHelper db)
        {
            _dal = new SalespersonDAL(db);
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
        public IActionResult Create(Salesperson s)
        {
            _dal.Insert(s);
            return RedirectToAction("Index");
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(string id)
        {
            var s = _dal.GetById(id);
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(Salesperson s)
        {
            _dal.Update(s);
            return RedirectToAction("Index");
        }
    }
}
