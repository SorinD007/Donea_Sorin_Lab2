using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Donea_Sorin_Lab2.Data;
using Donea_Sorin_Lab2.Models;

namespace Donea_Sorin_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Donea_Sorin_Lab2Context _context;

        public CreateModel(Donea_Sorin_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");

            // 🔥 AICI este ce îți lipsea — dropdown pentru Author
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "LastName");

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}