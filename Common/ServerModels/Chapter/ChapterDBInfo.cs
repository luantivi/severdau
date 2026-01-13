using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ChapterDBInfo
    {
        public int ChapterId{ get; set; }

        public List<int> BoxRewardList;
        public List<int> PassedDungeonIds;
        public List<int> StoryRewardList;

        public ChapterDBInfo()
        {
            BoxRewardList = new List<int>();
            PassedDungeonIds = new List<int>();
            StoryRewardList = new List<int>();
        }
    }
}
