using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Donea_Sorin_Lab2.Models;

namespace Donea_Sorin_Lab2.Data
{
    public class Donea_Sorin_Lab2Context : DbContext
    {
        public Donea_Sorin_Lab2Context(DbContextOptions<Donea_Sorin_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Donea_Sorin_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Donea_Sorin_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Donea_Sorin_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Donea_Sorin_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Donea_Sorin_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Donea_Sorin_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;


        // Metoda OnModelCreating este suprascrisă pentru a adăuga date inițiale (Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. SEEDING PENTRU AUTHOR
            modelBuilder.Entity<Author>().HasData(
                new Author { ID = 1, FirstName = "Mihai", LastName = "Eminescu" },
                new Author { ID = 2, FirstName = "Ion", LastName = "Creanga" },
                new Author { ID = 3, FirstName = "JK", LastName = "Rowling" }
            );

            // 2. SEEDING PENTRU PUBLISHER
            modelBuilder.Entity<Publisher>().HasData(
                new Publisher { ID = 1, PublisherName = "Humanitas" },
                new Publisher { ID = 2, PublisherName = "Polirom" }
            );

            // 3. SEEDING PENTRU MEMBER
            // Folosim email-uri simple pentru a evita problemele cu Identity (dacă este cazul)
            modelBuilder.Entity<Member>().HasData(
                new Member { ID = 1, FirstName = "Ana", LastName = "Popescu", Email = "ana.p@test.ro", Phone = "0722111222" },
                new Member { ID = 2, FirstName = "George", LastName = "Ionescu", Email = "george.i@test.ro", Phone = "0744333444" }
            );

            // 4. SEEDING PENTRU BOOK
            // Rețineți: Proprietățile Price și PublishingDate sunt necesare (conform Lab 6, pct. 16)
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    ID = 1,
                    Title = "Luceafarul",
                    Price = 15.00m,
                    PublishingDate = new DateTime(1883, 1, 1),
                    AuthorID = 1,
                    PublisherID = 1
                },
                new Book
                {
                    ID = 2,
                    Title = "Amintiri din Copilarie",
                    Price = 25.50m,
                    PublishingDate = new DateTime(1890, 5, 15),
                    AuthorID = 2,
                    PublisherID = 2
                },
                new Book
                {
                    ID = 3,
                    Title = "Harry Potter si Piatra Filozofala",
                    Price = 45.00m,
                    PublishingDate = new DateTime(1997, 6, 26),
                    AuthorID = 3,
                    PublisherID = 2
                }
            );

            // 5. SEEDING PENTRU BORROWING (Opțional, pentru a avea date în Lista Împrumuturi)
            modelBuilder.Entity<Borrowing>().HasData(
                new Borrowing
                {
                    ID = 1,
                    MemberID = 1,
                    BookID = 3,
                    BorrowDate = DateTime.Now.AddDays(-10),
                    ReturnDate = null
                },
                new Borrowing
                {
                    ID = 2,
                    MemberID = 2,
                    BookID = 1,
                    BorrowDate = DateTime.Now.AddDays(-5),
                    ReturnDate = DateTime.Now
                }
            );
        }
    }
}