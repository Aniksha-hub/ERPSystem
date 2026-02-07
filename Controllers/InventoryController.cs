using ERPSystem.DAL;
using ERPSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ERPSystem.Controllers
{
    public class InventoryController : Controller
    {
        private readonly InventoryDAL _dal;

        public InventoryController(DbHelper db)
        {
            _dal = new InventoryDAL(db);
        }

        public IActionResult Index()
        {
            List<Inventory> list = _dal.GetAllInventory();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Inventory i)
        {
            _dal.InsertInventory(i);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var inv = _dal.GetByItemCode(id);
            return View(inv);
        }

        [HttpPost]
        public IActionResult Edit(Inventory i)
        {
            _dal.UpdateInventory(i);
            return RedirectToAction("Index");
        }

       

    }
}
