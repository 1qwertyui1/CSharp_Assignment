using LibraryManagementExtended.Interface;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Abstraction;

public abstract class LibraryItemBase : ILibraryItem
{
  private string _title = string.Empty;
private string _publisher = string.Empty;

    private int _publicationYear;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 5 || !char.IsUpper(value[0]))
                throw new InvalidItemDataException("Title must be ≥5 chars and start with capital.");
            _title = value;
        }
    }

    public string Publisher
    {
        get => _publisher;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 6 || !char.IsUpper(value[0]))
                throw new InvalidItemDataException("Publisher must be ≥6 chars and start with capital.");
            _publisher = value;
        }
    }

    public int PublicationYear
    {
        get => _publicationYear;
        set
        {
            if (value < 1000 || value > DateTime.Now.Year)
                throw new InvalidItemDataException("Year must be 4 digits.");
            _publicationYear = value;
        }
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Title} | {Publisher} | {PublicationYear}");
    }

    public abstract string ToFileString();
}
