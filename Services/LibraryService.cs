using LibraryManagementExtended.Interface;
using LibraryManagementExtended.Model;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Service;

public class LibraryService
{
    private List<ILibraryItem> _items = new();
    private string file = "libraryData.txt";

    public LibraryService()
    {
        LoadFromFile();
    }

    public void AddItem(ILibraryItem item)
    {
        foreach (var existing in _items)
        {
            if (IsDuplicate(existing, item))
                throw new DuplicateException("Duplicate item found.");
        }

        _items.Add(item);
        SaveToFile();
    }

    private bool IsDuplicate(ILibraryItem a, ILibraryItem b)
    {
        if (a.GetType() != b.GetType()) return false;

        if (a.Title == b.Title &&
            a.Publisher == b.Publisher &&
            a.PublicationYear == b.PublicationYear)
        {
            if (a is Book ba && b is Book bb)
                return ba.Author == bb.Author;

            if (a is Magazine ma && b is Magazine mb)
                return ma.IssueNumber == mb.IssueNumber;

            if (a is Newspaper na && b is Newspaper nb)
                return na.Editor == nb.Editor;
        }

        return false;
    }

    public void DisplayAll()
    {
        foreach (var i in _items)
            i.DisplayInfo();
    }

    public void SaveToFile()
    {
        File.WriteAllLines(file, _items.Select(i => i.ToFileString()));
    }

    private void LoadFromFile()
    {
        if (!File.Exists(file)) return;

        foreach (var line in File.ReadAllLines(file))
        {
            var p = line.Split(',');

            if (p[0] == "Book")
                _items.Add(new Book { Title=p[1], Publisher=p[2], PublicationYear=int.Parse(p[3]), Author=p[4] });

            if (p[0] == "Magazine")
                _items.Add(new Magazine { Title=p[1], Publisher=p[2], PublicationYear=int.Parse(p[3]), IssueNumber=int.Parse(p[4]) });

            if (p[0] == "Newspaper")
                _items.Add(new Newspaper { Title=p[1], Publisher=p[2], PublicationYear=int.Parse(p[3]), Editor=p[4] });
        }
    }
}
