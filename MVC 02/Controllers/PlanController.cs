

    using MVC_02.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using MVC_02.data;
    using MVC_02.Models;

    namespace MVC_02.Controllers
    {
        public class PlanController : Controller
        {
            private readonly ApplicationDbContext db;

            public PlanController(ApplicationDbContext context)
            {
                db = context;
            }

            // GET: Plan/Index
            public IActionResult Index()
            {
                var plans = db.Plans
                    .AsNoTracking()
                    .ToList();

                return View(plans);
            }

            // GET: Plan/Details/5
            public IActionResult Details(int id)
            {
                var plan = db.Plans
                    .AsNoTracking()
                    .FirstOrDefault(p => p.Id == id);

                if (plan == null)
                    return NotFound();

                return View(plan);
            }

            // GET: Plan/Edit/5
            public IActionResult Edit(int id)
            {
                var plan = db.Plans.Find(id);

                if (plan == null)
                    return NotFound();

                return View(plan);
            }

            // POST: Plan/Edit
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(Plan model)
            {
                if (model.DurationDays < 1 || model.DurationDays > 365)
                {
                    ModelState.AddModelError(
                        "DurationDays", "Duration must be between 1 and 365 days.");
                }

                if (model.Price < 0)
                {
                    ModelState.AddModelError("Price", "Price cannot be negative.");
                }

                if (!ModelState.IsValid)
                    return View(model);

                var plan = db.Plans.Find(model.Id);

                if (plan == null)
                    return NotFound();

                bool hasActiveMemberships = db.Memberships.Any(m =>
                    m.PlanId == model.Id &&
                    !m.IsCancelled &&
                    m.EndDate > DateTime.Now);

                if (hasActiveMemberships)
                {
                    ModelState.AddModelError(
                        "",
                        "Cannot update a plan with active memberships.");

                    return View(model);
                }

                plan.Name = model.Name;
                plan.Description = model.Description;
                plan.DurationDays = model.DurationDays;
                plan.Price = model.Price;

                db.SaveChanges();

                TempData["Success"] = "Plan updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            // Activate or Deactivate Plan
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Activate(int id)
            {
                var plan = db.Plans.Find(id);

                if (plan == null)
                    return NotFound();

                // Deactivation is blocked if active memberships exist.
                if (plan.IsActive)
                {
                    bool hasActiveMemberships = db.Memberships.Any(m =>
                        m.PlanId == id &&
                        !m.IsCancelled &&
                        m.EndDate > DateTime.Now);

                    if (hasActiveMemberships)
                    {
                        TempData["Error"] =
                            "Cannot deactivate a plan with active memberships.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                plan.IsActive = !plan.IsActive;

                db.SaveChanges();

                TempData["Success"] = plan.IsActive
                    ? "Plan activated successfully."
                    : "Plan deactivated successfully.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
