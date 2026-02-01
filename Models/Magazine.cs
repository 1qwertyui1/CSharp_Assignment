using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Model;

public class Magazine : LibraryItemBase
{
    private int _issueNumber;

    public int IssueNumber
    {
        get => _issueNumber;
        set
        {
            if (value <= 0)
                throw new InvalidItemDataException("Issue must be positive.");
            _issueNumber = value;
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Issue: {IssueNumber}");
    }

    public override string ToFileString()
        => $"Magazine,{Title},{Publisher},{PublicationYear},{IssueNumber}";
}
