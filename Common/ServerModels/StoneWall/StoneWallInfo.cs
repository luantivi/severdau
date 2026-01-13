using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class StoneWallInfo
    {
        public int Type { get; set; }
        public int HammerNum { get; set; }

        public int[][] IndexInfos;

        public Dictionary<int, int> BoxesNumDic = new Dictionary<int, int>();

        public List<int> UnlockRewards = new List<int>();

        public void Clear()
        {
            HammerNum = 0;
            for (int i = 0; i < IndexInfos.Length; i++)
            {
                for (int j = 0; j < IndexInfos[i].Length; j++)
                {
                    IndexInfos[i][j] = 0;
                }
            }          
            BoxesNumDic.Clear();
            UnlockRewards.Clear();
        }

        public void Reset()
        {
            for (int i = 0; i < IndexInfos.Length; i++)
            {
                for (int j = 0; j < IndexInfos[i].Length; j++)
                {
                    IndexInfos[i][j] = 0;
                }
            }
            BoxesNumDic.Clear();
            UnlockRewards.Clear();
        }
    }
}
