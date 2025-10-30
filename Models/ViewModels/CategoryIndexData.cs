using System.Collections.Generic;
using Timar_Miruna_lab2.Models;

namespace Timar_Miruna_lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<Book> Books { get; set; } = new List<Book>();
    }
}

