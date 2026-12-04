namespace Models;

class Book
{
    public string Name { get; init; }
    public string Category { get; init; }
    public string Author { get; init; }
    public string Id { get; init; }
    public bool InUse { get; set; }

    public Person CurrentUser { get; set; }

    public void SetCurrentUser(Person user)
    {
        CurrentUser = user;
    }


}