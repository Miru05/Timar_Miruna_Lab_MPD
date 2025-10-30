using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Timar_Miruna_Lab2.Models;
using Timar_Miruna_lab2.Data;

namespace Timar_Miruna_lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Timar_Miruna_lab2.Data.Timar_Miruna_lab2Context _context;

        public IndexModel(Timar_Miruna_lab2.Data.Timar_Miruna_lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
            .Include(b => b.Publisher)
            .Include(b => b.Author)
            .ToListAsync();
        }
    }
}
