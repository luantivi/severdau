using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class WelfareTriggerItem
    {
        public int Id { get; set; }

        public int StartTime { get; set; }
        public int EndTime { get; set; }

        public WelfareTriggerState State { get; set; }

        public DateTime WaitTime { get; set; }

        public bool Wait { get; set; }

        //public WelfareTriggerItem(int id, WelfareTriggerState state, DateTime time)
        //{
        //    Id = id;
        //    State = state;
        //    StartTime = time;
        //}
    }
}
