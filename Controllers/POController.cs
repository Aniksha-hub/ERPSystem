using Microsoft.AspNetCore.Mvc;
using ERPSystem.DAL;
using ERPSystem.Models;

namespace ERPSystem.Controllers
{
    public class POController : Controller
    {
        private readonly PODAL _dal;
        private readonly IWebHostEnvironment _env;

        public POController(DbHelper db, IWebHostEnvironment env)
        {
            _dal = new PODAL(db);
            _env = env;
        }

        // LIST
        public IActionResult Index()
        {
            var list = _dal.GetAllPO();
            return View(list);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(PO p, IFormFile AttachmentFile)
        {
            // File Upload
            if (AttachmentFile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + "_" + AttachmentFile.FileName;
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                AttachmentFile.CopyTo(stream);

                p.Attachment = "/uploads/" + fileName;
            }

            _dal.InsertPO(p); // Auto OrderID generated
            return RedirectToAction("Index");
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var po = _dal.GetById(id);
            return View(po);
        }

        [HttpPost]
        public IActionResult Edit(PO p, IFormFile AttachmentFile)
        {
            // File Upload
            if (AttachmentFile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + "_" + AttachmentFile.FileName;
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                AttachmentFile.CopyTo(stream);

                p.Attachment = "/uploads/" + fileName;
            }

            _dal.UpdatePO(p);
            return RedirectToAction("Index");
        }
    }
}
