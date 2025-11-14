using System;
using System.Collections.Generic;

namespace MeetingApp
{
    public static class MeetingSchedule
    {
        public static List<Meeting> Meetings = new List<Meeting>();

        public static void SetMeeting(string fullname, DateTime from, DateTime to)
        {
            if (string.IsNullOrWhiteSpace(fullname))
            {
                Console.WriteLine("Full name cannot be null or whitespace.");
                return;
            }

            foreach (Meeting meeting in Meetings)
            {
                if (from < meeting.ToDate && to > meeting.FromDate)
                {
                    Console.WriteLine("Operation failed: Meeting overlaps with an existing meeting.");
                    return;
                }
            }

            Meetings.Add(new Meeting(from, to, fullname));
            Console.WriteLine("Meeting assigned successfully.");
        }

        public static int FindMeetingsCount(DateTime date)
        {
            int count = 0;
            foreach (var meeting in Meetings)
            {
                if (meeting.FromDate > date)
                {
                    count++;
                }
            }
            return count;
        }

        public static bool IsExistsMeetingByName(string name)
        {
            foreach (var meeting in Meetings)
            {
                if (meeting.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static List<Meeting> GetExistMeetings(string name)
        {
            List<Meeting> result = new List<Meeting>();
            foreach (var meeting in Meetings)
            {
                if (meeting.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(meeting);
                }
            }
            return result;
        }
    }
}
