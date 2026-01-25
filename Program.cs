using System;
using ConsoleApp4.Models;
using ConsoleApp4.Services;
using ConsoleApp4.CustomExceptions;

class Program
{
    static void Main()
    {
        LibraryService library = new();

        try
        {
            Book book = new()
            {
                Title = "The Great Gatsby",
                Author = "F Scott Fitzgerald",
                Publisher = "Scribner",
                PublicationYear = 1925
            };

            Magazine magazine = new()
            {
                Title = "Time Magazine",
                IssueNumber = 202,
                Publisher = "TimeInc",
                PublicationYear = 2023
            };

            library.AddItem(book);
            library.AddItem(magazine);

            library.DisplayAllItems();
        }
        catch (InvalidItemDataException ex)
        {
            Console.WriteLine($"Validation Error: {ex.Message}");
        }
        catch (DuplicateEntryException ex)
        {
            Console.WriteLine($"Duplicate Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nProgram execution completed.");
        }
    }
}
