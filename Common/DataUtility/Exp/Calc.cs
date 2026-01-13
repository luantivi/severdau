using DataProperty;
using System;
using System.Collections.Generic;

namespace DataUtility
{

    static public class Calc
    {
        static public int GetPCLevel(string jobID, uint exp)
        {
            //Data jobData = DataListManager.inst.GetData("Job", jobID);
            //string expType = jobData.GetString("expType");
            Data expData = DataListManager.inst.GetData("exp", (int)ExpType.Player);

            return GetLevel(expData, exp);
        }

        static public int GetPetLevel(int exp)
        {
            Data expData = DataListManager.inst.GetData("exp", (int)ExpType.Pet);
            return GetLevel(expData, (uint)exp);
        }

        static public int GetCardLevel(string expType, uint exp)
        {
            var expData = DataListManager.inst.GetData("CardEXP", expType);

            return GetLevel(expData, exp) - 1;
        }

        static public int GetFamilyLevel(int exp)
        {
            Data expData = DataListManager.inst.GetData("exp", (int)ExpType.Family);
            return GetLevel(expData, (uint)exp);
        }

        static public int GetFamilyPracticeLevel(int exp)
        {
            Data expData = DataListManager.inst.GetData("exp", (int)ExpType.FamilyPractice);
            return GetLevel(expData, (uint)exp);
        }

        static public int GetLevel(Data expData, uint exp)
        {
            int current_level = 1;

            foreach (var prop in expData)
            {
                int level = int.Parse(prop.Key.Replace("level", ""));
                int next_levelExp = prop.Value.GetInt();

                current_level = level;

                if (exp < next_levelExp)
                {
                    break;
                }
            }

            return current_level;
        }
    }
}