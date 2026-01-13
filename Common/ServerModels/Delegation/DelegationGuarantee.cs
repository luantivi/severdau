using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DelegationGuarantee
    {
        public int TaskId { get; private set; }
        public int NewEventNum { get; private set; }
        public int GuaranteeNum { get; private set; }
        //public int MaxQuality { get; private set; }
        private Dictionary<int, int> starWeightDic;
        public Dictionary<int, int> StarWeightDic { get { return starWeightDic; } }

        public DelegationGuarantee(Data data)
        {
            TaskId = data.GetInt("TaskId");
            NewEventNum = data.GetInt("NewEventNum");
            GuaranteeNum = data.GetInt("GuaranteeNum");
            //MaxQuality = data.GetInt("MaxQuality");

            starWeightDic = new Dictionary<int, int>();
            string starWeight = data.GetString("StarWeight");
            if (!string.IsNullOrEmpty(starWeight))
            {
                string[] starWeightListArr = StringSplit.GetArray("|", starWeight);
                int totalWeight = 0;
                foreach (var item in starWeightListArr)
                {
                    string[] starWeightArr = item.Split(':');
                    if (starWeightArr.Length < 2)
                    {
                        continue;
                    }
                    int weight = starWeightArr[0].ToInt();
                    totalWeight += weight;
                    int star = starWeightArr[1].ToInt();
                    starWeightDic.Add(totalWeight, star);
                }
                starWeightDic = starWeightDic.OrderByDescending(kv => kv.Key).ToDictionary(kv=>kv.Key, kv=>kv.Value);
            }
        }
    }
}
