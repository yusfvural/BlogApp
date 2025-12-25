using BlogApp.Data.Concrete.EfCore;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Controllers;

public class HomeController : Controller
{
    private readonly BlogContext _context;

    public HomeController(BlogContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        ViewBag.Message = "Hikayemiz ve Vizyonumuz"; // Daha profesyonel bir başlık
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        ViewData["Title"] = "İletişim";
        return View();
    }

    [HttpPost]
    public IActionResult Contact(ContactViewModel model)
    {
        if (ModelState.IsValid)
        {
            var message = new Entity.ContactMessage
            {
                Name = model.Name,
                Email = model.Email,
                Message = model.Message,
                SentAt = DateTime.Now
            };

            _context.ContactMessages.Add(message);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Mesajınız başarıyla iletildi. En kısa sürede size geri dönüş yapacağız.";
            return RedirectToAction("Index");
        }
        return View(model);
    }

    [HttpGet]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "admin")]
    public IActionResult Messages()
    {
        var messages = _context.ContactMessages.OrderByDescending(m => m.SentAt).ToList();
        return View(messages);
    }
}
