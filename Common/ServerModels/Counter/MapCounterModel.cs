using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class MapCounterModel
    {
        public CounterType Counter { get; set; }
        public CounterType CounterBuy { get; set; }

        public MapCounterModel(Data data)
        {
            Counter = (CounterType)data.GetInt("CounterType");
            CounterBuy = (CounterType)data.GetInt("CounterBuyType");
        }
    }
}
