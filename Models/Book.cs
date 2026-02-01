using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Model;

public class Book : LibraryItemBase
{
private string _author = string.Empty;

    public string Author
    {
        get => _author;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                throw new InvalidItemDataException("Author invalid.");
            _author = value;
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Author: {Author}");
    }

    public override string ToFileString()
        => $"Book,{Title},{Publisher},{PublicationYear},{Author}";
}
