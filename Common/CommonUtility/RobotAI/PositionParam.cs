using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class PositionParam
    {
        public JobType Job;
        public Vec2 Pos;
        public float HpPercent;
        public int Attack;
        public double DistancePower;

        public bool Valid = true;

        public PositionParam(JobType job_type, Vec2 pos, float hp_percent, int attack)
        {
            Job = job_type;
            Pos = pos;
            HpPercent = hp_percent;
            Attack = attack;
            Valid = true;
        }
    }
}
