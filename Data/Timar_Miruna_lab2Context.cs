using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Timar_Miruna_lab2.Models;

namespace Timar_Miruna_lab2.Data
{
    public class Timar_Miruna_lab2Context : DbContext
    {
        public Timar_Miruna_lab2Context (DbContextOptions<Timar_Miruna_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Timar_Miruna_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Timar_Miruna_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Timar_Miruna_lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Timar_Miruna_lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<BookCategory> BookCategory { get; set; } = default!;

    }
}
