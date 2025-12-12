using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering; // Esențial pentru SelectList
using Microsoft.EntityFrameworkCore; // Esențial pentru Include, dacă este necesar
using Donea_Sorin_Lab2.Data;
using Donea_Sorin_Lab2.Models;

namespace Donea_Sorin_Lab2.Pages.Borrowings
{
    public class CreateModel : PageModel
    {
        private readonly Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context _context;

        public CreateModel(Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context context)
        {
            _context = context;
        }

        // Metoda OnGet() populează listele derulante (SelectList)
        public IActionResult OnGet()
        {
            // 1. Populează lista pentru Membri
            // Folosește FullName (FirstName + LastName) pentru afișarea în listă
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");

            // 2. Populează lista pentru Cărți
            // Folosește Titlul cărții
            ViewData["BookID"] = new SelectList(_context.Book, "ID", "Title");

            return Page();
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;


        // Metoda OnPostAsync() gestionează salvarea datelor
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.Borrowing == null || Borrowing == null)
            {
                // Re-populează ViewData în caz de eroare de validare
                ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
                ViewData["BookID"] = new SelectList(_context.Book, "ID", "Title");
                return Page();
            }

            // Asigură că BorrowDate este setată la data curentă, deoarece este ascunsă (hidden) în formular
            // Deși ați setat-o în HTML, o reconfirmăm aici (sau puteți scoate câmpul din HTML și doar seta aici)
            Borrowing.BorrowDate = DateTime.Now;

            _context.Borrowing.Add(Borrowing);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}