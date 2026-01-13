using CommonUtility;
using EnumerateUtility;
using EnumerateUtility.Activity;
using System.Collections.Generic;

namespace ServerModels
{
    public class ActivityItem
    {
        public int Id { get; set; }
        public int CurNum { get; set; }
        public int State { get; set; }
        public int Param { get; set; }


        public void SetState(ActivityState state)
        {
            State = (int)state;
        }
    }

    public class SpecialActivityItem
    {
        public int Id { get; set; }

        public float CurNum = 0.00f;
        public int State { get; set; }

        public void SetState(ActivityState state)
        {
            State = (int)state;
        }
    }

    public class RunawayActivityItem
    {
        public int Id { get; set; }
        public int CurNum { get; set; }
        public int State { get; set; }


        public void SetState(ActivityState state)
        {
            State = (int)state;
        }
    }

    public class WebPayRebateItem
    {
        public int Id { get; set; }
        public bool isGet { get; set; }
       
        public Dictionary<string, float> ConditionCurNum;
        public int PayMode { get; set; }

        public WebPayRebateItem()
        {
            ConditionCurNum = new Dictionary<string, float>();
        }

        public string GetRebateRewardsByType(string conditionType, string[] rebateParam)
        {
            float curNum;
            string rewards = "";
            switch (conditionType)
            {
                case CommonConst.DIAMOND:
                    int ratio = rebateParam[0].ToInt();
                    int maxRebate = rebateParam[1].ToInt();
                    ConditionCurNum.TryGetValue(CommonConst.DIAMOND, out curNum);
                    int rebateDiamond = (int)(curNum * 0.01f * ratio);
                    int rewardDiamond = rebateDiamond > maxRebate ? maxRebate : rebateDiamond;
                    rewards = $"{(int)CurrenciesType.diamond}:{(int)RewardType.Currencies}:{rewardDiamond}";
                    break;
                default:
                    break;
            }
            return rewards;
        }
    }
}
