using System.Collections.Generic;
using Timar_Miruna_lab2.Models;

namespace Timar_Miruna_lab2.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}

