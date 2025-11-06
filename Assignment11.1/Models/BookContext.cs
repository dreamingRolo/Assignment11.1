using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment11._1.Models
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=books.db");
        }

        public void SeedData()
        {
            if (!Books.Any())
            {
                Books.AddRange(
                    new Book
                    {
                        ISBN = "9780143127741",
                        Title = "The Martian",
                        Author = "Andy Weir",
                        Description = "A stranded astronaut fights to survive on Mars.",
                        YearPublished = 2014,
                        Price = 15.99m
                    },
                    new Book
                    {
                        ISBN = "9780385545969",
                        Title = "Project Hail Mary",
                        Author = "Andy Weir",
                        Description = "A man wakes up alone on a spaceship, tasked with saving humanity.",
                        YearPublished = 2021,
                        Price = 19.99m
                    },
                    new Book
                    {
                        ISBN = "9780439708180",
                        Title = "Harry Potter and the Sorcerer's Stone",
                        Author = "J.K. Rowling",
                        Description = "The first book in the Harry Potter series.",
                        YearPublished = 1997,
                        Price = 9.99m
                    },
                    new Book
                    {
                        ISBN = "9780061120084",
                        Title = "To Kill a Mockingbird",
                        Author = "Harper Lee",
                        Description = "A classic novel of race and injustice in the American South.",
                        YearPublished = 1960,
                        Price = 12.99m
                    }
                );

                SaveChanges();
            }
        }

    }
}
