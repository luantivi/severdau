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
    public class SoulRingSpecModel
    {
        public int Id
        { get; private set; }
        public SoulRingSpecType Type
        { get; private set; }

        public int Param1;
        public KeyValuePair<float,float> Param2;

        public SoulRingSpecModel(Data data)
        {
            Id = data.ID;
            Type = (SoulRingSpecType)(data.GetInt("SpecType"));
            Param1 = data.GetInt("Param_1");
            Param2 = StringSplit.ParseToFloatPair(data.GetString("Param_2"));
        }
    }
}
