using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class Counter
    {
        public CounterType Type;
        public int Count;
        public int RecoryLastTime;
        //public DateTime RecoryNextTime;
        //public bool Changed = false;
        public Counter(CounterType type, int count)
        {
            Type = type;
            Count = count;
        }
    }
}
