using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using EnumerateUtility;

namespace ServerModels
{
    public class HeroStepNatureModel
    {
        public int Id { get; private set; }
        public int CardQuality { get; private set; }
        public int StepLevel { get; private set; }
        public Dictionary<NatureType, float> NatureList { get; private set; }

        public HeroStepNatureModel(Data data)
        {
            Id = data.ID;
            CardQuality = data.GetInt("CardQuality");
            StepLevel = data.GetInt("StepsLevel");
            NatureList = new Dictionary<NatureType, float>();

            foreach (NatureType item in Enum.GetValues(typeof(NatureType)))
            {
                Property property = data.Get(item.ToString());
                if (property != null)
                {
                    NatureList[item] = property.GetFloat();
                }
            }
        }
    }
}
