using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface ISoulBoneManager: IBaseScript
    {
        string GetAnimalAndBodyProbability(string input);

        Dictionary<int, int> GetAnimalProbability(List<int> animals);

        string GetMainNatureValue(int[] input);

        string GetAddAttr(string input);

        int GetMainNatureValue2(int[] input);

        int GetMainNatureValue3(int[] input, int max);

    }
}
