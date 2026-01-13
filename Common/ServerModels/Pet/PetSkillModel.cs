using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetInbornSkillModel
    {
        public int SkillSlot { get; private set; }
        public int Level { get; private set; }
        public int LevelUpWeight { get; private set; }
        public int BattlePower { get; private set; }

        public PetInbornSkillModel(Data data)
        {
            SkillSlot = data.GetInt("Slot");
            Level = data.GetInt("Level");
            LevelUpWeight = data.GetInt("LevelUpWeight");
            BattlePower = data.GetInt("BattlePower");
        }
    }

    public class PetPassiveSkillModel
    {
        public int Id { get; private set; }
        public int Slot { get; private set; }
        public int Quality { get; private set; }
        public int Weight { get; private set; }
        //public bool CanBaptize { get; private set; }
        private Dictionary<NatureType, int> addNatureRatios { get; set; }
        public Dictionary<NatureType, int> AddNatureRatios { get { return addNatureRatios; } }
        //private Dictionary<NatureType, int> addNatureValues { get; set; }
        //public Dictionary<NatureType, int> AddNatureValues { get { return addNatureValues; } }
        private Dictionary<NatureType, int> extraNatureRatios { get; set; }
        public Dictionary<NatureType, int> ExtraNatureRatios { get { return extraNatureRatios; } }

        public PetPassiveSkillModel(Data data)
        {
            Id = data.ID;
            Slot = data.GetInt("Slot");
            Quality = data.GetInt("Quality");
            Weight = data.GetInt("Weight");
            //CanBaptize = data.GetBoolean("CanBaptize");

            addNatureRatios = new Dictionary<NatureType, int>();
            string[] natureRatiosArr = StringSplit.GetArray("|", data.GetString("AddNatureRatio"));
            string[] natureRatioArr;
            foreach (string natureRatio in natureRatiosArr)
            {
                natureRatioArr = StringSplit.GetArray(":", natureRatio);
                addNatureRatios.Add((NatureType)int.Parse(natureRatioArr[0]), int.Parse(natureRatioArr[1]));
            }

            //addNatureValues = new Dictionary<NatureType, int>();
            //string[] natureValuesArr = StringSplit.GetArray("|", data.GetString("AddNatureValue"));
            //string[] natureValueArr;
            //foreach (string natureValue in natureValuesArr)
            //{
            //    natureValueArr = StringSplit.GetArray(":", natureValue);
            //    addNatureValues.Add((NatureType)int.Parse(natureValueArr[0]), int.Parse(natureValueArr[1]));
            //}

            extraNatureRatios = new Dictionary<NatureType, int>();
            string[] extraNatureRatiosArr = StringSplit.GetArray("|", data.GetString("ExtraNatureRatio"));
            string[] extraNatureRatioArr;
            foreach (string natureRatio in extraNatureRatiosArr)
            {
                extraNatureRatioArr = StringSplit.GetArray(":", natureRatio);
                extraNatureRatios.Add((NatureType)int.Parse(extraNatureRatioArr[0]), int.Parse(extraNatureRatioArr[1]));
            }
        }
    }
}
