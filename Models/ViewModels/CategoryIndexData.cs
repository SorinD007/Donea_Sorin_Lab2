namespace Donea_Sorin_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        // Proprietate pentru a stoca lista de categorii
        public IEnumerable<Category> Categories { get; set; }

        // Proprietate pentru a stoca lista de cărți din categoria selectată
        // O carte este legată de o categorie prin BookCategory
        public IEnumerable<Book> Books { get; set; }
    }
}
