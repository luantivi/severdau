using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SpaceTimeTowerInfo
    {
        public int TowerLevel { get; private set; }
        public int PassedTopLevel { get; private set; }

        private Dictionary<int, int> heroPool = new Dictionary<int, int>();
        public Dictionary<int, int> HeroPool { get { return heroPool; } }

        public int iCardPoolRefreshNum { get; private set; } /*\ 卡池当前刷新次数 /*/
        public int EventType { get; private set; }

        private List<int> paramList = new List<int>();
        public List<int> ParamList { get { return paramList; } }

        public DateTime StartTime { get; private set; }
        public int FailCount { get; private set; }
        public int ConsumeCoins { get; private set; }

        public List<int> lstGetAwardId { get; private set; }
        public List<int> lstProductId { get; private set; }
        public Dictionary<int, int> dicBuyNum { get; private set; }
        
        private Dictionary<int, int> guideSoulRestCounts = new Dictionary<int, int>();
        public  Dictionary<int, int> GuideSoulRestCounts
        {
            get { return guideSoulRestCounts; }
        }

        private Dictionary<int, int> optionalGuideSoulItems = new Dictionary<int, int>();
        public Dictionary<int, int> OptionalGuideSoulItems
        {
            get { return optionalGuideSoulItems; }
        }
        /// <summary>
        /// 是否点击了开始按钮
        /// </summary>
        public bool Started { get; private set; }
        /// <summary>
        /// 个人难度
        /// </summary>
        public int Period { get; private set; }
        /// <summary>
        /// 个人是否通关
        /// </summary>
        public bool Passed {get; private set; }
        /// <summary>
        /// 往期通过的难度
        /// </summary>
        public int PeriodPassedBefore {get; private set; }
        /// <summary>
        /// 阶段奖励期数
        /// </summary>
        public int StageRewardPeriod { get; private set; }
        /// <summary>
        /// 往期奖励领取状态
        /// </summary>
        public bool PastRewardsState { get; private set; }

        public SpaceTimeTowerInfo(int towerLevel, int passedTopLevel, Dictionary<int, int> heroPool, int iRefreshNum, int eventType, 
            List<int> paramList, DateTime startTime, List<int> lstGetAwardId, int failCount, int consumeCoins, List<int> lstProductId,
            Dictionary<int, int> dicBuyNum, Dictionary<int, int> guideSoulRestCounts, Dictionary<int, int> optionalGuideSoulItems, 
            bool started, int period, bool passed, int periodPassedBefore, int stageRewardPeriod, bool pastRewardsState)
        {
            TowerLevel = towerLevel;
            PassedTopLevel = passedTopLevel;
            this.heroPool = heroPool;
            iCardPoolRefreshNum = iRefreshNum;
            EventType = eventType;
            this.paramList = paramList;
            StartTime = startTime;
            this.lstGetAwardId = lstGetAwardId;
            FailCount = failCount;
            ConsumeCoins = consumeCoins;
            this.lstProductId = lstProductId;
            this.dicBuyNum = dicBuyNum;
            this.guideSoulRestCounts = guideSoulRestCounts;
            this.optionalGuideSoulItems = optionalGuideSoulItems;
            Started = started;
            Period = period;
            Passed = passed;
            PeriodPassedBefore = periodPassedBefore;
            StageRewardPeriod = stageRewardPeriod;
            PastRewardsState = pastRewardsState;
        }
    }
}
