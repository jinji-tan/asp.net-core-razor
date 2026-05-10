using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyCrud.Models;

namespace MyCrud.Pages.Book
{
    public class CreateModel : PageModel
    {

        private readonly MyAppDbContext _context;

        public CreateModel(MyAppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Books Books { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.Books == null || Books == null)
            {
                return Page();
            }
            _context.Books.Add(Books);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
