using System;
using ConsoleApp4.CustomExceptions;

namespace ConsoleApp4.Models
{
    public abstract class Item
    {
        private string _title;
        private string _publisher;
        private int _publicationYear;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidItemDataException("Title cannot be null or empty.");

                if (value.Length < 5)
                    throw new InvalidItemDataException("Title must be at least 5 characters long.");

                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Title must start with a capital letter.");

                _title = value;
            }
        }

        public string Publisher
        {
            get => _publisher;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidItemDataException("Publisher cannot be null or empty.");

                if (value.Length < 6)
                    throw new InvalidItemDataException("Publisher must be at least 6 characters long.");

                if (!char.IsUpper(value[0]))
                    throw new InvalidItemDataException("Publisher must start with a capital letter.");

                _publisher = value;
            }
        }

        public int PublicationYear
        {
            get => _publicationYear;
            set
            {
                if (value < 1000 || value > 9999)
                    throw new InvalidItemDataException("Publication year must be a 4-digit number.");

                _publicationYear = value;
            }
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
