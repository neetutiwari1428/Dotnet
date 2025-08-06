using System.Diagnostics;
using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        var posts = _context.BlogPosts.ToList();
        return View(posts);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(BlogPost post)
    {
        if (ModelState.IsValid)
        {
            _context.BlogPosts.Add(post);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(post);
    }

    public IActionResult Edit(int id)
    {
        var post = _context.BlogPosts.Find(id);
        if (post == null) return NotFound();
        return View(post);
    }

    [HttpPost]
    public IActionResult Edit(BlogPost post)
    {
        if (ModelState.IsValid)
        {
            _context.BlogPosts.Update(post);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(post);
    }

    public IActionResult Delete(int id)
    {
        var post = _context.BlogPosts.Find(id);
        if (post == null) return NotFound();
        return View(post);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var post = _context.BlogPosts.Find(id);
        _context.BlogPosts.Remove(post);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var post = _context.BlogPosts.FirstOrDefault(p => p.Id == id);
        if (post == null) return NotFound();
        return View(post);
    }

    
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
