using System;

namespace ConsoleApp4.CustomExceptions
{
    public class InvalidItemDataException : Exception
    {
        public InvalidItemDataException(string message) : base(message) { }
    }
}
