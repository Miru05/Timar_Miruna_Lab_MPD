using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Timar_Miruna_Lab2.Models;
using Timar_Miruna_lab2.Data;

namespace Timar_Miruna_lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Timar_Miruna_lab2.Data.Timar_Miruna_lab2Context _context;

        public CreateModel(Timar_Miruna_lab2.Data.Timar_Miruna_lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

       
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(_context.Author, "ID", "FullName", Book.AuthorID);
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
