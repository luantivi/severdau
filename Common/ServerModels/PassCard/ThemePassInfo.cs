using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ThemePassReward
    {
        public int Id { get; set; }
        public int ThemeType { get; set; }
        public int PassRewardType { get; set; }// 三种奖励类型 2 买了通行证的 1 都有的
        public string Reward { get; set; }// 内容
        public int AvailableLevel { get; set; }// 获取的等级，需要达到此等级     
    }

    public class ThemePassLevel
    {
        public int XmlId { get; set; }
        public int Id { get; set; }//不使用
        public int Level { get; set; }
        public int Exp { get; set; }
        public int DeltaExp { get; set; } //从上一个等级到达这个等级所需的经验     
    }

    public class DbThemePassItem
    {
        public int ThemeType { get; set; }
        public int PassLevel { get; set; }
        public int Exp { get; set; }
        public int Bought { get; set; }
        public string BasicRewardedLevels { get; set; }
        public string SuperRewardedLevels { get; set; }
    }
}
