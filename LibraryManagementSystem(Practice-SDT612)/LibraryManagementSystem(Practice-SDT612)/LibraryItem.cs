using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem_Practice_SDT612_
{
    public abstract class LibraryItem
    {
        private string _title;
        private DateTime _date;
        private double _baseLateFee;

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Title cannot be empty");
                }
                _title = value;
            }
        }

        public DateTime Date
        {
            get { return _date; }
            set
            {
                if (value > DateTime.Now)
                {
                    throw new ArgumentException("Borrow date cannot be set in the future");
                }
                _date = value;
            }
        }

        public double BaseLateFee
        {
            get { return _baseLateFee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Base late fee cannot be a negative number");
                }
                _baseLateFee = value;
            }
        }

        //Constructor 
        public LibraryItem(string title, DateTime date, double baseLateFee)
        {
            _title = title;
            _date = date;
            _baseLateFee = baseLateFee;
        }

        public abstract double CalculateLateFee(int daysOverdue);
        public abstract void DisplayDetails();

        //Virtual method 
        public virtual string GetItemType()
        {
            return "Generic item";
        }

    }

    //Child classes
    public class Book : LibraryItem
    {
        public Book(string title, DateTime dateTime, double baseLateFee)
            : base(title, dateTime, baseLateFee) { }


        public override double CalculateLateFee(int daysOverdue)
        {
            return BaseLateFee * daysOverdue * 1.0;
        }

        public override void DisplayDetails()
        {
            Console.WriteLine($"Book : {Title}, Date Borrowed : {Date}");
        }

        public override string GetItemType()
        {
            return "Book";
        }
    }

        public class Magazine : LibraryItem
        {
            public Magazine(string title, DateTime dateTime, double baseLateFee) : base(title, dateTime, baseLateFee) { }

            public override double CalculateLateFee(int daysOverdue)
            {
                return BaseLateFee * daysOverdue * 0.5;
            }

            public override void DisplayDetails()
            {
                Console.WriteLine($"Book : {Title}, Borrowed : {Date}");
            }

            public override string GetItemType()
            {
                return "Magazine";
            }
        }
            public class DVD : LibraryItem
            {
                public DVD(string title, DateTime dateTime, double baseLateFee) : base(title, dateTime, baseLateFee) { }

                public override double CalculateLateFee(int daysOverdue)
                {
                    return BaseLateFee * daysOverdue * 2.0;
                }

                public override void DisplayDetails()
                {
                    Console.WriteLine($"DVD : {Title}, Borrowed {Date}");
                }

                public override string GetItemType()
                {
                    return "DVD";
                }
            }
        }
