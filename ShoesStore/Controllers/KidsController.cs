using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoesStore.Controllers
{
    public class KidsController : Controller
    {
        // GET: Kids
        public ActionResult Index()
        {
            return View();
        }
    }
}