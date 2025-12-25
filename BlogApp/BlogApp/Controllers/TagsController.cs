using BlogApp.Data.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers;

public class TagsController : Controller
{
    private ITagRepository _tagRepository;

    public TagsController(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _tagRepository.Tags.ToListAsync());
    }
}
