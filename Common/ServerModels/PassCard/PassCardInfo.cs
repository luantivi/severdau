using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PassCardTaskItem
    {
        public int Id { get; set; }
        public int ParamType { get; set; }
        public int CurNum { get; set; }

        public int ParamNum { get; set; }// not in db

        public int Exp { get; set; }// not in db

        public int Time { get; set; }

        public bool Rewarded { get; set; }

        public PassTaskLoopType LoopType { get; set;}// not in db
    }

    public class PassRechargeLevel
    {
        public int Id { get; set; }
        public int AddLevel { get; set; }//充值所获得的等级
        public int RechargeId { get; set; }//充值表上的对应项
        public string Reward { get; set; }//额外奖励的reward字符串
    }

    public class PassReward
    {
        public int Id { get; set; }
        public int PassPeriod { get; set; }
        public int PassRewardType { get; set; }// 三种奖励类型 2 买了通行证的 1 都有的 3 每日奖励
        public string Reward { get; set; }// 内容
        public int AvailableLevel { get; set; }// 获取的等级，需要达到此等级
        public int IsLoop { get; set; }// 是否循环
        public int LoopGap { get; set; }//循环时用的等级差，多少等级循环一次
    }

    public class PassTask
    {
        public int Id { get; set; }
        public int PassPeriod { get; set; }
        public int PassTaskType { get; set; }// 通行证的任务类型
        public string TaskParam { get; set; }

        public int ParamNum { get; set; }

        public Dictionary<string, int> ParamChecks = new Dictionary<string, int>();

        public Dictionary<string, HashSet<int>> ParamChecksList = new Dictionary<string, HashSet<int>>();

        

        public int LoopType { get; set; }// 任务循环的类型
        public int AvailableLevel { get; set; }// 可以被展示的等级

        public int Exp = 2000; // 完成获得的经验

        public string Reward { get; set; } //


    }

    public class PassLevel
    {
        public int Id { get; set; }//不使用
        public int Level { get; set; } //

        public int Exp { get; set; }
        public int DeltaExp { get; set; } //从上一个等级到达这个等级所需的经验

        public PassLevel Clone()
        {
            PassLevel item = new PassLevel();
            item.Id = Id;
            item.Level = Level;
            item.Exp = Exp;
            item.DeltaExp = DeltaExp;
            return item;
        }
    }
}
