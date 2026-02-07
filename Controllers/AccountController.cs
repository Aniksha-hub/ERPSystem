using Microsoft.AspNetCore.Mvc;
using ERPSystem.Models;
using ERPSystem.DAL;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbHelper _db;

        public AccountController(DbHelper db)
        {
            _db = db;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            using (SqlConnection con = _db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LoginUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginId", model.LoginId);
                cmd.Parameters.AddWithValue("@Password", model.Password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    HttpContext.Session.SetString("LoginId", dr["LoginId"].ToString());
                    HttpContext.Session.SetString("Role", dr["Role"].ToString());

                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.Error = "Invalid Login Credentials";
                    return View();
                }
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
