namespace LibraryManagementExtended.CustomException;

public class DuplicateException : Exception
{
    public DuplicateException(string msg) : base(msg) {}
}
