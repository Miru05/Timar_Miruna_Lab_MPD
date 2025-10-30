using System.Collections.Generic;
using Timar_Miruna_lab2.Models;

namespace Timar_Miruna_lab2.Models
{
    public class BookData
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<BookCategory> BookCategories { get; set; }
    }
}

