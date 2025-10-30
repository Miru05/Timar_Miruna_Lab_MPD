using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Timar_Miruna_lab2.Data;
using Timar_Miruna_lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Timar_Miruna_lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Timar_Miruna_lab2Context _context;

        public IndexModel(Timar_Miruna_lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        // Sort + search
        public string TitleSort { get; set; }
        public string DateSort { get; set; }
        public string CurrentFilter { get; set; }
        public string CurrentSort { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
            CurrentSort = sortOrder;
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            DateSort = sortOrder == "Date" ? "date_desc" : "Date";

            IQueryable<Book> booksIQ = from b in _context.Book
                                       select b;

            // Căutare după titlu
            if (!String.IsNullOrEmpty(searchString))
            {
                booksIQ = booksIQ.Where(b => b.Title.Contains(searchString));
            }

            // Sortare
            switch (sortOrder)
            {
                case "title_desc":
                    booksIQ = booksIQ.OrderByDescending(b => b.Title);
                    break;
                case "Date":
                    booksIQ = booksIQ.OrderBy(b => b.PublishingDate);
                    break;
                case "date_desc":
                    booksIQ = booksIQ.OrderByDescending(b => b.PublishingDate);
                    break;
                default:
                    booksIQ = booksIQ.OrderBy(b => b.Title);
                    break;
            }

            Book = await booksIQ
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
