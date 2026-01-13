using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class PetModel
    {
        public int Id
        { get; private set; }

        public int Type
        { get; private set; }

        public int InitLevel
        { get; private set; }

        public int InitBreakLevel
        { get; private set; }

        public float Radius
        { get; private set; }

        public float WalkRange
        { get; private set; }

        public float TransmitDistance
        { get; private set; }

        public float FollowDistance
        { get; private set; }

        public float AttackRange
        { get; private set; }

        public float HateRatio
        { get; private set; }

        public float HateRange 
        { get; private set; }

        public float HateRefreshTime
        { get; private set; }

        //public float ForgiveTime
        //{ get; private set; }

        public int PRO_RUN_IN_BATTLE
        { get; private set; }
        public int PRO_RUN_OUT_BATTLE
        { get; private set; }
        public List<int> Triggers
        { get; private set; }

        public List<int> InbornSkills
        { get; private set; }

        public List<int> NormalAttacks
        { get; private set; }

        public PetModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            InitLevel = data.GetInt("InitLevel");
            InitBreakLevel = data.GetInt("InitBreakLevel");

            Radius = data.GetFloat("radius");
            WalkRange = data.GetFloat("WalkRange");
            TransmitDistance = data.GetFloat("TransmitDistance");
            FollowDistance = data.GetFloat("FollowDistance");

            AttackRange = data.GetFloat("AttaclRange");
            HateRatio = data.GetFloat("HateRatio");
            HateRange = data.GetFloat("HateRange");
            HateRefreshTime = data.GetFloat("HateRefreshTime");
            //ForgiveTime = data.GetFloat("ForgiveTime");

            PRO_RUN_IN_BATTLE = data.GetInt("PRO_RUN_IN_BATTLE");
            PRO_RUN_OUT_BATTLE = data.GetInt("PRO_RUN_OUT_BATTLE");

            Triggers = new List<int>();
            string[] triggerStrs = data.GetString("Triggers").Split('|');
            foreach (var str in triggerStrs)
            {
                int triggerId;
                if (int.TryParse(str, out triggerId))
                {
                    Triggers.Add(triggerId);
                }
            }

            InbornSkills = new List<int>();
            string[] inbornSkills = data.GetString("Skills").Split('|');
            foreach (var skill in inbornSkills)
            {
                int skillId;
                if (int.TryParse(skill, out skillId))
                {
                    InbornSkills.Add(skillId);
                }
            }

            NormalAttacks = new List<int>();
            string[] normallAttaks = data.GetString("NormalAttacks").Split('|');
            foreach (var skill in normallAttaks)
            {
                int skillId;
                if (int.TryParse(skill, out skillId))
                {
                    NormalAttacks.Add(skillId);
                }
            }
        }
    }
}
