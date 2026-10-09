using COMP2139_ICE.Data;
using COMP2139_ICE.Models;
using Microsoft.AspNetCore.Mvc;

namespace COMP2139_ICE.Controllers;

public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectController(ApplicationDbContext context)
    {
        _context = context;
    }

    // get the project list
    [HttpGet]
    public IActionResult Index()
    {
        var projects = _context.Projects.OrderBy(p=>p.ProjectId).ToList();
        return View(projects);
    }

    [HttpGet]
    public IActionResult Details(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpGet]
    public IActionResult Create() => View();

    // save the new project
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Description,StartDate,EndDate,Status")] Project project)
    {
        ValidateDates(project);
        if(!ModelState.IsValid) return View(project);

        _context.Projects.Add(project);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ProjectId,Name,Description,StartDate,EndDate,Status")] Project input)
    {
        if (id != input.ProjectId) return NotFound();
        ValidateDates(input);
        if (!ModelState.IsValid) return View(input);

        var existing = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        if(existing == null) return NotFound();

        // update the fields from the form
        existing.Name = input.Name;
        existing.Description = input.Description;
        existing.StartDate = input.StartDate;
        existing.EndDate = input.EndDate;
        existing.Status = input.Status;

        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        if(project == null) return NotFound();

        _context.Projects.Remove(project);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void ValidateDates(Project project)
    {
        if(project.StartDate.HasValue && project.EndDate.HasValue &&
            project.EndDate.Value < project.StartDate.Value)
        {
            ModelState.AddModelError(nameof(Project.EndDate),
                "End Date must be on or after Start Date.");
        }
    }
}
