using Donea_Sorin_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Donea_Sorin_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context _context;

        public EditModel(Donea_Sorin_Lab2.Data.Donea_Sorin_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Borrowing == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            if (borrowing == null)
            {
                return NotFound();
            }
            Borrowing = borrowing;

            // CORECȚIE: Popularea ViewData cu nume complete (similar cu Create)

            // 1. Populează lista de Cărți cu Titlu și Numele Complet al Autorului
            var bookList = _context.Book
                .Include(b => b.Author)
                .Select(x => new
                {
                    x.ID,
                    BookFullName = x.Title + " - " +
                                  (x.Author != null ? x.Author.FullName : "Fără Autor")
                })
                .ToList();

            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName", Borrowing.BookID);

            // 2. Populează lista de Membri cu FullName
            var memberList = _context.Member
                .Select(m => new
                {
                    m.ID,
                    m.FullName
                })
                .ToList();

            ViewData["MemberID"] = new SelectList(memberList, "ID", "FullName", Borrowing.MemberID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reîncărcăm View Data cu nume și detalii în caz de eroare de validare
                // Atenție! Trebuie să recreăm listele derulante înainte de a returna pagina
                return await OnGetAsync(Borrowing.ID);
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return (_context.Borrowing?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}