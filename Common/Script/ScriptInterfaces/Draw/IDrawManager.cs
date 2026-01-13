using CommonUtility;
using ServerModels;
using System.Collections.Generic;

namespace ScriptInterfaces
{
    public interface IDrawManager : IBaseScript
    {
        Dictionary<int, int> GetDrawQualityResult(int drawType, int num, bool getBlessing, DrawCounterItem history, 
                                            Dictionary<int, int> ratioList, int totalRatio, DrawQualityModel drawQuality);

        List<int[]> GetDrawHeroResult(int pcUid, DrawCountHerosModel countHeros, int noSameQuality, bool isSingle, DrawCounterItem history,
                                            Dictionary<int, int> qualityList, Dictionary<int, DrawHeroQualityModel> heroQualityRatioLsit);


        void GetDrawStarResult(int pcUid, int num, Dictionary<int, int> getStar, List<int> normalStar, List<int> specialStar,
                                        Dictionary<int, int> ratioList, List<int> normalResult, List<int> specialResult);

        int GetHeroIdByRatio(int totalRatio, Dictionary<int, int> ratioLsit);

    }

}
