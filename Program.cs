using LibraryManagementExtended.Service;
using LibraryManagementExtended.Model;

var lib = new LibraryService();

while (true)
{
    Console.WriteLine("\n1 Add Book");
    Console.WriteLine("2 Add Magazine");
    Console.WriteLine("3 Add Newspaper");
    Console.WriteLine("4 Show All");
    Console.WriteLine("5 Exit");

    var choice = Console.ReadLine();

    try
    {
        if (choice == "1")
        {
            var b = new Book();
            Console.Write("Title: "); b.Title = Console.ReadLine();
            Console.Write("Publisher: "); b.Publisher = Console.ReadLine();
            Console.Write("Year: "); b.PublicationYear = int.Parse(Console.ReadLine());
            Console.Write("Author: "); b.Author = Console.ReadLine();
            lib.AddItem(b);
        }

        else if (choice == "2")
        {
            var m = new Magazine();
            Console.Write("Title: "); m.Title = Console.ReadLine();
            Console.Write("Publisher: "); m.Publisher = Console.ReadLine();
            Console.Write("Year: "); m.PublicationYear = int.Parse(Console.ReadLine());
            Console.Write("Issue: "); m.IssueNumber = int.Parse(Console.ReadLine());
            lib.AddItem(m);
        }

        else if (choice == "3")
        {
            var n = new Newspaper();
            Console.Write("Title: "); n.Title = Console.ReadLine();
            Console.Write("Publisher: "); n.Publisher = Console.ReadLine();
            Console.Write("Year: "); n.PublicationYear = int.Parse(Console.ReadLine());
            Console.Write("Editor: "); n.Editor = Console.ReadLine();
            lib.AddItem(n);
        }

        else if (choice == "4")
            lib.DisplayAll();

        else if (choice == "5")
            break;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}
