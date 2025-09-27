namespace Library_Management_System.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Author Author { get; set; }
    }
}
