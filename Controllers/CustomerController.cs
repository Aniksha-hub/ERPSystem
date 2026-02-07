using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;

namespace ERPSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerDAL _dal;

        public CustomerController(DbHelper db)
        {
            _dal = new CustomerDAL(db);
        }

        // LIST
        public IActionResult Index()
        {
            var list = _dal.GetAllCustomers();
            return View(list);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CustomerMaster c)
        {
            _dal.InsertCustomer(c);
            return RedirectToAction("Index");
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(string id)
        {
            var c = _dal.GetCustomerById(id);
            return View(c);
        }

        [HttpPost]
        public IActionResult Edit(CustomerMaster c)
        {
            _dal.UpdateCustomer(c);
            return RedirectToAction("Index");
        }
    }
}
