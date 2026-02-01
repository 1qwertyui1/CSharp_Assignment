namespace LibraryManagementExtended.CustomException;

public class InvalidItemDataException : Exception
{
    public InvalidItemDataException(string msg) : base(msg) {}
}
