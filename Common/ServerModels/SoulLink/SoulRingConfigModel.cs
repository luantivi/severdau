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
    public class SoulRingConfigModel
    {
        public int Id
        { get; private set; }

        public int AbsorbHelperMaxCount
        { get; private set; }

        public TimeSpan AbsorbHelpMinTime
        { get; private set; }

        public int ElementYearLimit { get; private set; }

        public Dictionary<int, TimeSpan> AbsorbTime { get; private set; }

        public int[] AdditionalNatureYearLimit { get; private set; }

        public TimeSpan GetAbsorbTime(int slot)
        {
            TimeSpan timeSpan;
            AbsorbTime.TryGetValue(slot, out timeSpan);
            return timeSpan;
        }

        public void Init(Data data)
        {
            Id = data.ID;
            AbsorbHelperMaxCount = data.GetInt("AbsorbHelperMaxCount");
            AbsorbHelpMinTime =TimeSpan.FromSeconds( data.GetInt("AbsorbHelpMinTime"));
            ElementYearLimit = data.GetInt("ElementYearLimit");

            AbsorbTime = new Dictionary<int, TimeSpan>();
            string[] timeStr = data.GetString("AbsorbTime").Split('|');
            for (int i = 0; i < timeStr.Length; i++)
            {
                AbsorbTime.Add(i + 1, TimeSpan.FromSeconds(int.Parse(timeStr[i])));
            }
          
            string[] addNaYearArr = StringSplit.GetArray("|", data.GetString("AdditionalNatureYearLimit"));
            AdditionalNatureYearLimit = new int[addNaYearArr.Length];
            for (int i = 0; i < addNaYearArr.Length; i++)
            {
                AdditionalNatureYearLimit[i] = int.Parse(addNaYearArr[i]);
            }
        }
    }
}
