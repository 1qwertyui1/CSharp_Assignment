using System;
using ConsoleApp4.CustomExceptions;

namespace ConsoleApp4.Models
{
    public class Book : Item
    {
        private string _author;

        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidItemDataException("Author cannot be null or empty.");

                if (value.Length < 5)
                    throw new InvalidItemDataException("Author name must be at least 5 characters long.");

                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Author name must start with a capital letter.");

                _author = value;
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Book] Title: {Title}, Author: {Author}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
