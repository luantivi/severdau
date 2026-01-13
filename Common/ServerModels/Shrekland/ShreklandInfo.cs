using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ShreklandInfo
    {
        public int RewardLevel { get; private set; }
        public int StepIndex { get; private set; }
        public int Score { get; private set; }

        private List<int> gridRewards = new List<int>();
        public List<int> GridRewards { get { return gridRewards; } }

        private List<int> scoreRewards = new List<int>();
        public List<int> ScoreRewards { get { return scoreRewards; } }

        public ShreklandInfo(int rewardLevel, int stepIndex, int score, List<int> gridRewards, List<int> scoreRewards)
        {
            RewardLevel = rewardLevel;
            StepIndex = stepIndex;
            Score = score;
            this.gridRewards = gridRewards;
            this.scoreRewards = scoreRewards;
        }
    }
}
