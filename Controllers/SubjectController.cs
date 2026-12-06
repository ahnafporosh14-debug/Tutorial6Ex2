using System.Web;
using System.Web.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class SubjectController : Controller
    {
        // GET: Subject
        public string Index()
        {
            return "Welcome to the ICT272 subject homepage";
        }

        public string subjects()
        {
            return "This page is to show the list of subjects that the student is enrolled in";
        }

        public string Details(string SubjectId)
        {
            return HttpUtility.HtmlEncode("Subject Code: " + SubjectId);
        }

        public ActionResult Edit(int SubjectId)
        {
            // update subject to the database

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int SubjectId)
        {
            // delete student from the database whose id matches with specified id

            return RedirectToAction("Index");
        }
    }
}
