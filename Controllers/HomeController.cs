using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Pinkney.Models;
using SQLitePCL;

namespace Mission06_Pinkney.Controllers;

public class HomeController : Controller
{
    //create an instance with larger scope to store variable
    private MovieContext _context;
    public HomeController(MovieContext temp) //Constructor
    {
        _context = temp;
    }
    
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Form()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Form(Movie response)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();
            
            return View("Confirmation", response);
        }
        return View(response);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}