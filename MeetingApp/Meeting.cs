using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeetingApp
{
    public class Meeting
    {
        static int count = 0; 
        public int ID;
        public DateTime FromDate;
        public DateTime ToDate;
        public string Name;


        public Meeting(DateTime FromDate, DateTime ToDate, string Name)
        {
            count++;
            this.ID = count;
            this.FromDate = FromDate;
            this.ToDate = ToDate;
            this.Name = Name;
        }
    }
}
