using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TreasureFlyInfo
    {
        public int zoneTreasureId;

        public Vec2 start = new Vec2();
        public Vec2 end = new Vec2();

        public bool needBlack;
        public bool needFlyAnim;
        public bool needSetPos;

        public bool isUsing;

        public DateTime syncTime = DateTime.Now;
        public bool needSync = false;

        public float randomLimit;

        public int MapId { get; set; }

        public bool FishEndFix = false;

        public void Clear()
        {
            needBlack = false;
            needFlyAnim = false;
            needSetPos = false;
            isUsing = false;
            FishEndFix = false;
        }
    }
}
