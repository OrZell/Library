namespace Models;

class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Id { get; init; }

    public List<Book> UserBooks { get; set; }
}