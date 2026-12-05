using Models;

namespace Services;

class MainLoop
{
    public  Library Library { get; set; }

    public void Loop()
    {
        while (true)
        {
            if (Library != null)
            {
                MainMaenu();
            }
            else
            {
                FirstStage();
            }
        }
    }


    public string MainMaenu()
    {
        Console.WriteLine("Make Yoor Choice");
        Console.WriteLine("1) See All Books");
        Console.WriteLine("2) See Used Books");
        Console.WriteLine("3) See Unused Books");
        return Console.ReadLine();
    }

    public void FirstStage()
    {
        Console.WriteLine("You have to create a library");

        
        Console.WriteLine("Enter Lib Name");
        string Name = Console.ReadLine();

        Console.WriteLine("Enter Lib Id");
        string Id = Console.ReadLine();

        Library = new Library(Name, Id);
    }
}