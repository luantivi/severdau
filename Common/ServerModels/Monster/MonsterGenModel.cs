using CommonUtility;
using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.Monster
{
    public class MonsterGenModel
    {
        public int Id { get; private set; }

        public int MonsterId { get; private set; }

        public int MapId { get; private set; }
        public MonsterModelType ModelType { get; private set; }
        public MonsterGenType GenType { get; private set; }

        public string GenParam { get; private set; }

        public int GenCount { get; private set; }

        public int GenRange { get; private set; }

        public int GenAngle { get; private set; }

        public float GenPosX { get; private set; }

        public float GenPosY { get; private set; }

        public MonsterGenPosType GenPosType { get; private set; }
        public string GenPosParam { get; private set; }

        public float GenDelay { get; private set; }

        public MonsterRegenType RegenType { get; private set; }
        public string RegenParam { get; private set; }
        public int BattleStage { get; private set; }

        public Vec2 WalkStraightVec { get; private set; }

        public MonsterGenModel(Data data )
        {
            Id = data.ID;
            MonsterId = data.GetInt("MonsterId");
            MapId = data.GetInt("MapId");
            ModelType = (MonsterModelType)(data.GetInt("MonsterType"));
            GenType = (MonsterGenType)(data.GetInt("GenType"));
            GenParam = data.GetString("GenParam");
            GenCount = data.GetInt("GenCount");
            GenRange = data.GetInt("GenRange");
            GenAngle = data.GetInt("GenAngle");
            GenPosX = data.GetFloat("GenPosX");
            GenPosY = data.GetFloat("GenPosY");

            GenPosType = (MonsterGenPosType)(data.GetInt("GenPosType"));
            GenPosParam = data.GetString("GenPosParam");
            GenDelay = data.GetFloat("GenDelay");

            RegenType = (MonsterRegenType)(data.GetInt("RegenType"));
            RegenParam = data.GetString("RegenParam");
            BattleStage = data.GetInt("BattleStage");
            WalkStraightVec = new Vec2(data.GetFloat("WalkStraightPosX"), data.GetFloat("WalkStraightPosY"));
        }

    }
}
