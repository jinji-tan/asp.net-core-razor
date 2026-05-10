using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyCrud.Models;

namespace MyCrud.Pages.Book
{
    public class EditModel : PageModel
    {
        private readonly MyAppDbContext _context;

        public EditModel(MyAppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Books Books { get; set; } = default;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return RedirectToPage("./Index");
            }

            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return RedirectToPage("./Index");
            }
            Books = book;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Books.Update(Books);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
