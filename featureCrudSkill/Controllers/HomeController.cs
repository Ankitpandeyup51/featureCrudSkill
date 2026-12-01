using featureCrudSkill.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace featureCrudSkill.Controllers
{
    public class HomeController : Controller
    {
        DBLayer db = new DBLayer();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Registration()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        
        public ActionResult Update(int? id)
        {
            string query = "select * from Registration where id=@id";
            DataTable dt = db.GetData(query,new SqlParameter("@id",id));
            ViewBag.Message = "Your contact page.";
            if(dt.Rows.Count>0)
            return View(dt);
            else
                return RedirectToAction("Registration");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registration(RModel model)
        {
            if (model.password != model.ConfirmPassword)
            {
                ViewBag.Message = "Password does not match!";
                return View(model);
            }

            string query = @"INSERT INTO Registration
    (name, email, phone, dob, password, address, gender)
    VALUES
    (@Name, @Email, @Phone, @Dob, @Password, @Address, @Gender)";

            SqlParameter[] parameters =
            {
        new SqlParameter("@Name", model.Name),
        new SqlParameter("@Email", model.Email),
        new SqlParameter("@Phone", model.Phone),

        new SqlParameter("@Dob", SqlDbType.DateTime)
        {
            Value = model.Dob
        },

        new SqlParameter("@Password", model.password),
        new SqlParameter("@Address", model.Address),
        new SqlParameter("@Gender", model.Gender)
    };

            DBLayer db = new DBLayer();

            int result = db.AddDeleteUpdate(query, parameters);

            if (result > 0)
            {
                TempData["Message"] = "Record updated Successfully!";
                return RedirectToAction("Dashboard","Admin");
            }

            ViewBag.Message = "Registration Failed!";
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(RModel model)
        {
          
            string query = @"Update Registration
    set name=@Name, email= @Email, phone=@Phone, dob= @Dob, password=@Password, address=@Address, gender=@Gender where id=@Id";

            SqlParameter[] parameters =
            {
        new SqlParameter("@Id", model.Id),
        new SqlParameter("@Name", model.Name),
        new SqlParameter("@Email", model.Email),
        new SqlParameter("@Phone", model.Phone),

        new SqlParameter("@Dob", SqlDbType.DateTime)
        {
            Value = model.Dob
        },

        new SqlParameter("@Password", model.password),
        new SqlParameter("@Address", model.Address),
        new SqlParameter("@Gender", model.Gender)
    };

            DBLayer db = new DBLayer();

            int result = db.AddDeleteUpdate(query, parameters);

            if (result > 0)
            {
                TempData["Message"] = "Registration Successfully!";
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                ViewBag.Message = "Update Failed!";
                return View();
            }

          
        }
        public ActionResult Login()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
        public ActionResult Delete(int? id)
        {
            string query = "delete from Registration where id=@id";
            int res = db.AddDeleteUpdate(query, new SqlParameter("@id", id));
            ViewBag.Message = "Your contact page.";
            if (res > 0)
                return Content("<script>alert('Record deleted successfully');location.href='/Admin/Dashboard';</script>");
            else
                return RedirectToAction("Dashboard", "Admin");
        }


    }
}