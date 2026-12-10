using MVC_02.data;
using Microsoft.AspNetCore.Mvc;
using MVC_02.data;

namespace MVC_02.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db;

        public HomeController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            ViewBag.MembersCount = db.Members.Count();
            ViewBag.TrainersCount = db.Trainers.Count();
            ViewBag.PlansCount = db.Plans.Count(p => p.IsActive);
            ViewBag.SessionsCount = db.Sessions.Count();

            ViewBag.ActiveMembershipsCount = db.Memberships.Count(m =>
                !m.IsCancelled && m.EndDate > DateTime.Now);

            return View();
        }
    }
}
