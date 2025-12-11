using Donea_Sorin_Lab2.Data;
using Donea_Sorin_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Donea_Sorin_Lab2.Pages.Borrowings
{
    public class CreateModel : PageModel
    {
        private readonly Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context _context;

        public CreateModel(Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // Populează lista de Cărți cu Titlu și Numele Complet al Autorului
            var bookList = _context.Book
                .Include(b => b.Author)
                .Select(x => new
                {
                    x.ID,
                    BookFullName = x.Title + " - " +
                                  (x.Author != null ? x.Author.FullName : "Fără Autor")
                })
                .ToList();

            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName");

            // Populează lista de Membri cu FullName
            var memberList = _context.Member
                .Select(m => new
                {
                    m.ID,
                    m.FullName
                })
                .ToList();

            ViewData["MemberID"] = new SelectList(memberList, "ID", "FullName");

            return Page();
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
           

            if (!ModelState.IsValid)
            {

                OnGet();
                return Page();
            }

            _context.Borrowing.Add(Borrowing);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}