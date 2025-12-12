using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Donea_Sorin_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }

        // Proprietatea FirstName (similar Lab 6, pct. 14)
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Prenumele trebuie sa inceapa cu majuscula (ex. Ana sau Ana Maria sau Ana-Maria")]
        [StringLength(30, MinimumLength = 3)]
        public string? FirstName { get; set; }

        // Proprietatea LastName (similar Lab 6, pct. 12)
        [RegularExpression(@"^[A-Z]+[a-z\s]*$")]
        [StringLength(30, MinimumLength = 3)]
        public string? LastName { get; set; }

        [StringLength(70)]
        public string? Adress { get; set; }

        // CORECTIE: Email-ul trebuie să fie nullable sau forțat non-null pentru a rezolva eroarea
        public string Email { get; set; } = null!; // Rezolvă eroarea de nulabilitate: Non-nullable property 'Email'...

        // **SARGINA 3: Modificarea expresiei regulate pentru a începe cu 0**
        [RegularExpression(@"^0\s*([0-9]{3})[-.\s]?([0-9]{3})[-.\s]?([0-9]{3})$",
            ErrorMessage = "Telefonul trebuie sa fie de forma '0XXX XXX XXX' sau '0XXX-XXX-XXX' si sa inceapa obligatoriu cu 0.")]
        public string? Phone { get; set; }

        [Display(Name = "Full Name")]
        public string FullName // Proprietate calculată
        {
            get
            {
                // Utilizarea proprietăților nullable (FirstName?, LastName?)
                return $"{FirstName ?? ""} {LastName ?? ""}".Trim();
            }
        }

        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}