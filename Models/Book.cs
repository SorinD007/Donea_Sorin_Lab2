using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy; // Această referință nu pare necesară, o puteți ignora dacă nu o folosiți

namespace Donea_Sorin_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }

        // **CORECTIE SI SARGINA 2:** Titlu obligatoriu si lungime [3, 150]
        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string Title { get; set; } = null!; // Rezolvă eroarea de nulabilitate pentru Title

        [Column(TypeName = "decimal(6, 2)")]
        [Range(0.01, 500)]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? AuthorID { get; set; }
        public Author? Author { get; set; }
        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }
        public Borrowing? Borrowing { get; set; }

        // Proprietate de colecție lăsată nullable (cu ?) pentru a preveni erori EF Query
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}