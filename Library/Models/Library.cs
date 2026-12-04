namespace Models;

class Library
{
    public string Name { get; init; }
    public string Id { get; init; }
    public List<Person> Users { get; set; }
    public List<Book> Books { get; set; }

    public List<Book> GetAllBooks()
    {
        return Books;
    }

    public List<Book> GetAllUsedBooks()
    {
        return Books.Where(book => book.InUse).ToList();
    }

    public List<Book> GetAllUnusedBooks()
    {
        return Books.Where(book => !book.InUse).ToList();
    }
}