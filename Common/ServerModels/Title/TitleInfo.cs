using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TitleInfo
    {
        public int Id { get; private set; }
       
        public int ObtainCondition { get; private set; }

        public int SubType { get; private set; }

        public string ConditionNumber { get; private set; }
   
        public string Reward { get; private set; }

        public Dictionary<int, int> NatureList = new Dictionary<int, int>();    

        public TitleInfo(Data data)
        {
            Id = data.ID;
            ObtainCondition = data.GetInt("obtainCondition");
            SubType = data.GetInt("subType");
            ConditionNumber = data.GetString("conditionNumber");
            //Param = data.GetString("param");
            Reward = data.GetString("reward");
            string natrueStr = data.GetString("natureRatio");
            AddNature(natrueStr);
            
        }

        private void AddNature(string natrueStr)
        {
            NatureList.Clear();
            if (!string.IsNullOrEmpty(natrueStr))
            {
                string[] natureArray = CommonUtility.StringSplit.GetArray("|", natrueStr);
                foreach (var natureItem in natureArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", natureItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    NatureList[key] = value;
                }
            }
        }
        //-----------------------------------
    }

    public class DbTitleItem
    {
        public int Id { get; set; }
        public int State { get; set; }
        public int FinishCount { get; set; }
        public int Used { get; set; }
    }
}
