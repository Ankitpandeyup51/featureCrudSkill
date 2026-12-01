
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using featureCrudSkill.Models;

namespace YourProject.Controllers
{
    public class AdminController : Controller
    {
        DBLayer db = new DBLayer();
        public ActionResult Dashboard()
        {
            string query = "SELECT * FROM Registration ORDER BY Id DESC";

          

            DataTable dt = db.GetData(query);

            ViewBag.TotalUsers = dt.Rows.Count;

            return View(dt);
        }
    }
}
