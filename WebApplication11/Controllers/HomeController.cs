using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.ViewModels;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;

        public HomeController(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                                      .Include(b => b.Comments)
                                      .ToListAsync();
            return View(books);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                                     .Include(b => b.Comments)
                                     .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();

            return View(new DetailsViewModel
            {
                Book = book,
                BookId = book.Id,
                Comments = book.Comments
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(DetailsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var comment = new Comment
                {
                    BookId = model.BookId,
                    Content = model.Comment!
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();


                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }

            var book = await _context.Books
                                     .Include(b => b.Comments)
                                     .FirstOrDefaultAsync(b => b.Id == model.BookId);

            if (book == null) return NotFound();

            var detailsViewModel = new DetailsViewModel
            {
                Book = book,
                BookId = book.Id,
                Comments = book.Comments,
                Comment = model.Comment
            };

            return View(nameof(Details), detailsViewModel);
        }
    }
}
