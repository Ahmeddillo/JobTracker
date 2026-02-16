using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using JobTracker.Models;
using JobTracker.Enums;
using JobTracker.Data;

namespace JobTracker.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Applications
        public IActionResult Index()
        {
            var applications = _context.JobApplications.ToList();
            return View(applications);
        }

        // GET: Applications/Create
        [HttpGet]
        public IActionResult Create()
        {

            ViewBag.StatusList = Enum.GetValues(typeof(ApplicationStatus))
                .Cast<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = GetStatusDisplayText(s)
                })
                .ToList();

            var model = new JobApplication
            {
                AppliedDate = DateTime.Now
            };

            return View(model);
        }

        // GET: Applications/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // 1) önce ID'yi bul
            var application = _context.JobApplications.Find(id);

            // 2) Yoksa, olmadığını gösteren kod satrını yaz
            if (application == null)
            {
                return NotFound();
            }

            // 3) Enum Metodu
            ViewBag.StatusList = Enum.GetValues(typeof(ApplicationStatus))
                .Cast<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = GetStatusDisplayText(s)
                })
                .ToList();

            // 4) application view'sını döndürünüz!
            return View(application);
        }

        // POST: Applications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(JobApplication application)
        {
            if(application.AppliedDate > DateTime.Now)
            {
                ModelState.AddModelError("AppliedDate", "Application date cannot be in the future");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Önce add yap sonra save yap
                    _context.JobApplications.Add(application);
                    _context.SaveChanges();

                    TempData["Success"] = "✅ Application added successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while saving. Please try again.");
                }
            }

            ViewBag.StatusList = Enum.GetValues(typeof(ApplicationStatus))
                .Cast<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = GetStatusDisplayText(s)
                })
                .ToList();

            return View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, JobApplication application)
        {
            if (id != application.Id)
            {
                return NotFound();
            }

            if (application.AppliedDate > DateTime.Now)
            {
                ModelState.AddModelError("AppliedDate", "Application date cannot be in the future");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(application);
                    _context.SaveChanges();

                    TempData["Success"] = "✅ Application updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while updating. Please try again.");
                }
            }

            ViewBag.StatusList = Enum.GetValues(typeof (ApplicationStatus))
                .Cast<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = GetStatusDisplayText(s)
                })
                .ToList();

            return View(application);
        }

        private string GetStatusDisplayText(ApplicationStatus status)
        {
            return status switch
            {
                ApplicationStatus.Applied => "📝 Applied",
                ApplicationStatus.Interview => "🤝 Interview",
                ApplicationStatus.Rejected => "❌ Rejected",
                ApplicationStatus.Offer => "🎉 Offer",
                _ => status.ToString()
            };
        }
    }
}