using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Donea_Sorin_Lab2.Data;
using Donea_Sorin_Lab2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Donea_Sorin_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Donea_Sorin_Lab2Context _context;

        public IndexModel(Donea_Sorin_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)  // încarcă autorul
                .ToListAsync();
        }
    }
}