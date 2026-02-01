using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Model;

public class Newspaper : LibraryItemBase
{
  private string _editor = string.Empty;

    public string Editor
    {
        get => _editor;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidItemDataException("Editor required.");
            _editor = value;
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Editor: {Editor}");
    }

    public override string ToFileString()
        => $"Newspaper,{Title},{Publisher},{PublicationYear},{Editor}";
}
