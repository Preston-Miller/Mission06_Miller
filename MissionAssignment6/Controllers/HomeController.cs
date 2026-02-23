using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MissionAssignment6.Models;

namespace MissionAssignment6.Controllers;

public class HomeController : Controller
{

    private JoeHiltonContext _context;
    public HomeController(JoeHiltonContext temp) //Constructor
    {
        _context = temp;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnow()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult MovieEntry()
    {
        return View();
    }

    [HttpPost]
    public IActionResult MovieEntry(Movie response)
    {
        _context.Movies.Add(response);
        _context.SaveChanges();
        return View("Confirmation", response);
    }
}