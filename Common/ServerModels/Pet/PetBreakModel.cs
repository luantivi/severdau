using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetBreakModel
    {
        public int InbornSkillLevelUp { get; private set; }
        public int UnlockInbornSkill { get; private set; }
        public int UnlockPassiveSkill { get; private set; }
        public int ExtraPassiveSkillNum { get; private set; }
        public int BreakConsumeNum { get; private set; }

        public PetBreakModel(Data data)
        {
            InbornSkillLevelUp = data.GetInt("InbornSkillLevelUp");
            UnlockInbornSkill = data.GetInt("UnlockInbornSkill");
            UnlockPassiveSkill = data.GetInt("UnlockPassiveSkill");
            ExtraPassiveSkillNum = data.GetInt("ExtraPassiveSkillNum");
            BreakConsumeNum = data.GetInt("BreakConsumeNum");
        }
    }
}
