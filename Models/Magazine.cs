using System;
using ConsoleApp4.CustomExceptions;

namespace ConsoleApp4.Models
{
    public class Magazine : Item
    {
        private int _issueNumber;

        public int IssueNumber
        {
            get => _issueNumber;
            set
            {
                if (value <= 0)
                    throw new InvalidItemDataException("Issue number must be a positive number.");

                _issueNumber = value;
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Magazine] Title: {Title}, Issue: {IssueNumber}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
