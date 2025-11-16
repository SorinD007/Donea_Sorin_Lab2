namespace Donea_Sorin_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }  // cheia primară
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Relație: un autor poate avea mai multe cărți
        public ICollection<Book>? Books { get; set; }
    }
}
