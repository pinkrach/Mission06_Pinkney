using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
    
        return View(new Movie());
    }
    
    [HttpPost]
    public IActionResult Form(Movie response)
    {
        //only saves if passes validation
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();

            // RE-FETCH the movie with the Category join included
            var detailedResponse = _context.Movies
                .Include(x => x.Category)
                .Single(x => x.MovieId == response.MovieId);

            return View("Confirmation", detailedResponse);
        }

        // If validation fails
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View(response);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    public IActionResult FilmCollection()
    {
        //Linq, need to join the tables
        var movies = _context.Movies
            .Include(m => m.Category)
            .ToList();

        return View(movies);

    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var recordToEdit = _context.Movies
            .Single(x => x.MovieId == id);
        
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        
        return View("Form", recordToEdit);
    }
    
    [HttpPost]
    public IActionResult Edit(Movie updatedInfo)
    {
        if (ModelState.IsValid)
        {
            _context.Update(updatedInfo); // This prepares the update based on the MovieId
            _context.SaveChanges();
        
            return RedirectToAction("FilmCollection");
        }

        // If validation fails
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("Form", updatedInfo);
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Movies
            .Single(x => x.MovieId == id);
        
        return View("Delete", recordToDelete);
    }
    
    [HttpPost]
    public IActionResult Delete(Movie recordToDelete)
    {
        _context.Movies.Remove(recordToDelete);
        _context.SaveChanges();
        
        return RedirectToAction("FilmCollection");
    }
}