namespace LibraryManagementSystem_Practice_SDT612_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<LibraryItem> list = new List<LibraryItem>();

            list.Add(new Book("Guide to LoL", DateTime.Now.AddDays(-10), 5.2));
            list.Add(new Magazine("Vogue", DateTime.Now.AddDays(-5), 4.0));
            list.Add(new DVD("Superman", DateTime.Now.AddDays(-12), 4.5));

            Console.WriteLine("=== Library Report Processor ===");

            //Loop through the collections
            foreach(LibraryItem item in list)
            {
                item.DisplayDetails();

                string type = item.GetItemType();
                double lateFee = item.CalculateLateFee(3);

                Console.WriteLine($" Item type : {item}");
                Console.WriteLine($"Overdue balance : (3 Days Charge) R{lateFee}");
            }
            Console.WriteLine("Press any key to close the program");
            Console.ReadKey();
        }
    }
}
