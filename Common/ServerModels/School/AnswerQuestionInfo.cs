using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class AnswerQuestionInfo
    {
        public int Type { get; set; }
        public List<int> Questions { get; set; }
        //key:"itemId", value:rewards
        public Dictionary<string, string> AccumulateRewards { get; set; }
        public DateTime StartTime { get; set; }//时间是今天就是answerd      
        public bool Rewarded { get; set; }

        public bool Answered { get; set; }
        public int CurIndex { get; set; }//当前应答题号
        public bool IsInsert { get; set; }
        public bool NeedUpdate { get; set; }

        public AnswerQuestionInfo()
        {
            Questions = new List<int>();
            AccumulateRewards = new Dictionary<string, string>();
        }

        public string GetAccumulateRewardsStr()
        {
            string rewards = "";

            foreach (var kv in AccumulateRewards)
            {
                rewards += kv.Value + "|";
            }

            return rewards;
        }

        public void AddAccumulateRewards(string rewardStr)
        {
            if (string.IsNullOrEmpty(rewardStr))
            {
                return;
            }
            string[] rewards = StringSplit.GetArray("|", rewardStr);
            string[] addReward;
            string origin;
            foreach (string item in rewards)
            {
                addReward = StringSplit.GetArray(":", item);
                if (addReward.Length != 3)
                {
                    continue;
                }
                if (AccumulateRewards.TryGetValue(addReward[0], out origin))
                {
                    string[] originArr = StringSplit.GetArray(":", origin);
                    int curNum = originArr[2].ToInt() + addReward[2].ToInt();
                    AccumulateRewards[addReward[0]] = originArr[0] + ":" + originArr[1] + ":" + curNum;
                }
                else
                {
                    AccumulateRewards.Add(addReward[0], item);
                }
            }
        }

        public void Refresh(List<int> questions)
        {
            Questions.Clear();
            Questions.AddRange(questions);
            AccumulateRewards.Clear();
            Rewarded = false;
            Answered = false;
            CurIndex = 0;
        }
    }

    public class AnswerQuestionModel
    {
        public int Id { get; private set; }
        public int Type { get; private set; }
        public int RightAnswer { get; private set; }
        public string Reward { get; private set; }

        public AnswerQuestionModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            RightAnswer = data.GetInt("RightAnswer");
            Reward = data.GetString("Reward");
        }
    }

    public class AnswerQuestionConfig
    {
        public int Id { get; private set; }
        public int CountDownTime { get; private set; }
        public int QuestionsNum { get; private set; }
        public int DelayTime { get; private set; }
        public int Email { get; private set; }

        public AnswerQuestionConfig(Data data)
        {
            Id = data.ID;
            CountDownTime = data.GetInt("CountDownTime");
            QuestionsNum = data.GetInt("QuestionsNum");
            DelayTime = data.GetInt("DelayTime");
            Email = data.GetInt("Email");
        }
    }
}
