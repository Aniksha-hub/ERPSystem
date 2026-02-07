using ERPSystem.DAL;
using ERPSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ERPSystem.Controllers
{
    public class ItemMasterController : Controller
    {
        private readonly ItemMasterDAL _dal;

        public ItemMasterController(DbHelper db)
        {
            _dal = new ItemMasterDAL(db);
        }

        public IActionResult Index()
        {
            List<ItemMaster> list = _dal.GetAllItemMaster();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ItemMaster i)
        {
            _dal.InsertItemMaster(i);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var item = _dal.GetByCode(id);
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(ItemMaster i)
        {
            _dal.UpdateItemMaster(i);
            return RedirectToAction("Index");
        }

        
    }
}
