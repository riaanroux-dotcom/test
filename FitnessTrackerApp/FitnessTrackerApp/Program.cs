using System;
using System.Collections.Generic;

namespace FitnessTrackerApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Instantiate a collection
            List<Membership> list = new List<Membership>();

            list.Add(new BasicMembership("Rhyno", DateTime.Now.AddMonths(-6), 200.0));
            list.Add(new PremuimMembership("Marko", DateTime.Now.AddYears(-1), 450.0));
            list.Add(new VIPMembership("Momo", DateTime.Now.AddDays(-15), 800.0));

            // Loop through the collection
            Console.WriteLine("--- Fitness Tracker Subscription Details ---\n");
            foreach (Membership member in list)
            {
                member.DisplayMembershipDetails();
                string Tier = member.GetTierName();
                Console.WriteLine($"Tier : {Tier}");

                double totalFee = member.CalculateMonthlyFee(4);
                Console.WriteLine($"Monthly Fee (with 4 extra workouts) : R{totalFee:F2}");
                Console.WriteLine("---------------------------------------------------------------------");
            }
            Console.ReadKey();
        }
    } // <--- Properly closes the Program class

    public abstract class Membership
    {
        private string _memberName;
        private DateTime _joinDate;
        private double _baseMonthlyFee;

        public string MemberName
        {
            get { return _memberName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("The fields are empty");
                }
                _memberName = value;
            }
        }

        public DateTime JoinDate
        {
            get { return _joinDate; }
            set
            {
                if (value > DateTime.Now)
                {
                    throw new ArgumentException("Join date cannot be in the future");
                }
                _joinDate = value;
            }
        }

        public double MonthlyFee
        {
            get { return _baseMonthlyFee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("The fee cannot be a negative number");
                }
                _baseMonthlyFee = value;
            }
        }

        public Membership(string memberName, DateTime joinDate, double baseMonthlyFee)
        {
            MemberName = memberName;
            JoinDate = joinDate;
            MonthlyFee = baseMonthlyFee;
        }

        public abstract double CalculateMonthlyFee(int extraWorkouts);
        public abstract void DisplayMembershipDetails();

        public virtual string GetTierName()
        {
            return "Generic Tier";
        }
    } // <--- Properly closes the Membership class

    public class BasicMembership : Membership
    {
        public BasicMembership(string memberName, DateTime joinDate, double baseMonthlyFee)
            : base(memberName, joinDate, baseMonthlyFee) { }

        public override double CalculateMonthlyFee(int extraWorkouts)
        {
            return MonthlyFee + (extraWorkouts * 5.0);
        }

        public override void DisplayMembershipDetails()
        {
            Console.WriteLine($" Basic Member: {MemberName}, Joined : {JoinDate.ToShortDateString()}");
        }

        public override string GetTierName()
        {
            return "Basic";
        }
    }

    public class PremuimMembership : Membership
    {
        public PremuimMembership(string memberName, DateTime joinDate, double baseMonthlyFee)
            : base(memberName, joinDate, baseMonthlyFee) { }

        public override double CalculateMonthlyFee(int extraWorkouts)
        {
            return MonthlyFee;
        }

        public override void DisplayMembershipDetails()
        {
            Console.WriteLine($"Premium Member: {MemberName}, Joined : {JoinDate.ToShortDateString()}");
        }

        public override string GetTierName()
        {
            return "Premium";
        }
    }

    public class VIPMembership : Membership
    {
        public VIPMembership(string memberName, DateTime joinDate, double baseMonthlyFee)
            : base(memberName, joinDate, baseMonthlyFee) { }

        public override double CalculateMonthlyFee(int extraWorkouts)
        {
            // Fixed brackets so the 10% discount applies to the total fee amount correctly
            return (MonthlyFee + (extraWorkouts * 2.5)) * 0.90;
        }

        public override void DisplayMembershipDetails()
        {
            Console.WriteLine($"VIP Elite Member: {MemberName}, Joined : {JoinDate.ToShortDateString()} - All-Access Pass");
        }

        public override string GetTierName()
        {
            return "VIP";
        }
    }
} // <--- Properly closes the FitnessTrackerApp namespace