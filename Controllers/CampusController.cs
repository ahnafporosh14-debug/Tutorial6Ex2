using System.Web.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class CampusController : Controller
    {
        // GET: Campus/Overview
        public string Overview()
        {
            return "Welcome to our campus.";
        }

        // GET: Campus/Locations
        public string Locations()
        {
            return "Our campus locations are listed here.";
        }
    }
}