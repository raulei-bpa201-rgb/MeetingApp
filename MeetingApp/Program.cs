namespace MeetingApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- Meeting Menu ---");
                Console.WriteLine("1. Add Meeting");
                Console.WriteLine("2. Count Meetings After Date");
                Console.WriteLine("3. Check Meeting By Name");
                Console.WriteLine("4. List Meetings By Name");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMeetingMenu();
                        break;
                    case "2":
                        CountMeetingsMenu();
                        break;
                    case "3":
                        CheckMeetingMenu();
                        break;
                    case "4":
                        ListMeetingsMenu();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        static void AddMeetingMenu()
        {
            Console.Write("Enter meeting name: ");
            string name = Console.ReadLine();

            Console.Write("Enter start date and time (yyyy-MM-dd HH:mm): ");
            DateTime from = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter end date and time (yyyy-MM-dd HH:mm): ");
            DateTime to = DateTime.Parse(Console.ReadLine());

            MeetingSchedule.SetMeeting(name, from, to);
        }

        static void CountMeetingsMenu()
        {
            Console.Write("Enter date to count meetings after (yyyy-MM-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            int count = MeetingSchedule.FindMeetingsCount(date);
            Console.WriteLine($"Number of meetings after {date.ToShortDateString()}: {count}");
        }

        static void CheckMeetingMenu()
        {
            Console.Write("Enter name to check: ");
            string name = Console.ReadLine();
            bool exists = MeetingSchedule.IsExistsMeetingByName(name);
            Console.WriteLine(exists ? "Meeting exists." : "No meeting found with that name.");
        }

        static void ListMeetingsMenu()
        {
            Console.Write("Enter name to list meetings: ");
            string name = Console.ReadLine();
            var meetings = MeetingSchedule.GetExistMeetings(name);
            if (meetings.Count == 0)
            {
                Console.WriteLine("No meetings found.");
            }
            else
            {
                Console.WriteLine("Found meetings:");
                foreach (var m in meetings)
                {
                    Console.WriteLine($"{m.Name} | {m.FromDate} - {m.ToDate}");
                }
            }
        
        }
    }
}
