

    using AutoMapper;
    using MVC_02.Models;
    using MVC_02.ViewModels;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;
    using MVC_02.data;
    using MVC_02.ViewModels;
    using static System.Collections.Specialized.BitVector32;

    namespace MVC_02.Controllers
    {
        public class SessionController : Controller
        {
            private readonly ApplicationDbContext db;
            private readonly IMapper mapper;

            public SessionController(ApplicationDbContext context, IMapper mapper)
            {
                db = context;
                this.mapper = mapper;
            }

            private void LoadTrainers()
            {
                ViewBag.Trainers = new SelectList(
                    db.Trainers.ToList(),
                    "Id",
                    "Name");
            }

            // GET: Session/Index
            public IActionResult Index()
            {
                var sessions = db.Sessions
                    .AsNoTracking()
                    .ToList();

                return View(sessions);
            }

            // GET: Session/Create
            public IActionResult Create()
            {
                LoadTrainers();
                return View();
            }

            // POST: Session/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(SessionViewModel model)
            {
                if (model.EndDate <= model.StartDate)
                {
                    ModelState.AddModelError(
                        "EndDate", "End date must be after start date.");
                }

                bool trainerExists = db.Trainers.Any(t => t.Id == model.TrainerId);

                if (!trainerExists)
                {
                    ModelState.AddModelError(
                        "TrainerId", "Please select a valid trainer.");
                }

                if (!ModelState.IsValid)
                {
                    LoadTrainers();
                    return View(model);
                }

            var session = mapper.Map<Session>(model);

                db.Sessions.Add(session);
                db.SaveChanges();

                TempData["Success"] = "Session created successfully.";

                return RedirectToAction(nameof(Index));
            }

            // GET: Session/Details/5
            public IActionResult Details(int id)
            {
                var session = db.Sessions
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Id == id);

                if (session == null)
                    return NotFound();

                ViewBag.TrainerName = db.Trainers
                    .Where(t => t.Id == session.TrainerId)
                    .Select(t => t.Name)
                    .FirstOrDefault();

                return View(session);
            }

            // GET: Session/Edit/5
            public IActionResult Edit(int id)
            {
                var session = db.Sessions.Find(id);

                if (session == null)
                    return NotFound();

                LoadTrainers();

                return View(mapper.Map<SessionViewModel>(session));
            }

            // POST: Session/Edit
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(SessionViewModel model)
            {
                if (model.EndDate <= model.StartDate)
                {
                    ModelState.AddModelError(
                        "EndDate", "End date must be after start date.");
                }

                if (!db.Trainers.Any(t => t.Id == model.TrainerId))
                {
                    ModelState.AddModelError(
                        "TrainerId", "Please select a valid trainer.");
                }

                if (!ModelState.IsValid)
                {
                    LoadTrainers();
                    return View(model);
                }

                var session = db.Sessions.Find(model.Id);

                if (session == null)
                    return NotFound();

                mapper.Map(model, session);

                db.SaveChanges();

                TempData["Success"] = "Session updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            // GET: Session/Delete/5
            public IActionResult Delete(int id)
            {
                var session = db.Sessions.Find(id);

                if (session == null)
                    return NotFound();

                return View(session);
            }

            // POST: Session/DeleteConfirmed/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                var session = db.Sessions.Find(id);

                if (session == null)
                    return NotFound();

                db.Sessions.Remove(session);
                db.SaveChanges();

                TempData["Success"] = "Session deleted successfully.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
