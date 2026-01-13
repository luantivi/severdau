using CommonUtility;
using DataProperty;
using System.Collections.Generic;

namespace ServerModels.HidderWeapon
{
    public class DevilTrainingConfig
    {
        public int Type { get; private set; }
        public int CostItem { get; private set; }
        public int CostDiamond { get; private set; }
        public int BuyMaxCount { get; private set; }
        public string SuperRewardNumRatio { get; private set; }
        public string HighRewardNumRatio { get; private set; }
        public string MidRewardNumRatio { get; private set; }

        public Dictionary<int, int> SuperRewardNumRatioDic { get; private set; }
        public Dictionary<int, int> HighRewardNumRatioDic { get; private set; }
        public Dictionary<int, int> MidRewardNumRatioDic { get; private set; }

        public int SuperNumRatioSum { get; private set; }
        public int HighNumRatioSum { get; private set; }
        public int MidNumRatioSum { get; private set; }
        public DevilTrainingConfig(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Type = data.ID;
            CostItem = data.GetInt("CostItem");
            CostDiamond = data.GetInt("CostDiamond");
            BuyMaxCount = data.GetInt("BuyMaxCount");
            SuperRewardNumRatio = data.GetString("SuperRewardNumRatio");
            HighRewardNumRatio = data.GetString("HighRewardNumRatio");
            MidRewardNumRatio = data.GetString("MidRewardNumRatio");

            InitSuperRewardNumRatio(SuperRewardNumRatio);
            InitHighRewardNumRatio(HighRewardNumRatio);
            InitMidRewardNumRatio(MidRewardNumRatio);
        }
        public int GetSuperRewardNum()
        {
            int num;
            if (SuperRewardNumRatioDic == null || SuperRewardNumRatioDic.Count == 0)
            {
                return -1;
            }
            num = RAND.RandValue(SuperRewardNumRatioDic, SuperNumRatioSum);
            return num;
        }
        public int GetHighRewardNum()
        {
            int num;
            if (HighRewardNumRatioDic == null || HighRewardNumRatioDic.Count == 0)
            {
                return -1;
            }
            num = RAND.RandValue(HighRewardNumRatioDic, HighNumRatioSum);
            return num;
        }
        public int GetMidRewardNum()
        {
            int num;
            if (MidRewardNumRatioDic == null || MidRewardNumRatioDic.Count == 0)
            {
                return -1;
            }
            num = RAND.RandValue(MidRewardNumRatioDic, MidNumRatioSum);
            return num;
        }

        public void InitSuperRewardNumRatio(string SuperRewardNumRatio)
        {
            if (!string.IsNullOrEmpty(SuperRewardNumRatio))
            {
                int sum = 0;
                string[] ratioArray = StringSplit.GetArray("|", SuperRewardNumRatio);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    SuperRewardNumRatioDic.Add(key, value);
                    sum += value;
                }
                SuperNumRatioSum = sum;
            }
        }
        public void InitHighRewardNumRatio(string HighRewardNumRatio)
        {
            if (!string.IsNullOrEmpty(HighRewardNumRatio))
            {
                int sum = 0;
                string[] ratioArray = StringSplit.GetArray("|", HighRewardNumRatio);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    HighRewardNumRatioDic.Add(key, value);
                    sum += value;
                }
                HighNumRatioSum = sum;
            }
        }
        public void InitMidRewardNumRatio(string MidRewardNumRatio)
        {
            if (!string.IsNullOrEmpty(MidRewardNumRatio))
            {
                int sum = 0;
                string[] ratioArray = StringSplit.GetArray("|", MidRewardNumRatio);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    MidRewardNumRatioDic.Add(key, value);
                    sum += value;
                }
                MidNumRatioSum = sum;
            }
        }

    }

    public class DevilTrainingRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Type { get; private set; }
        public string Param { get; private set; }
        public int Ratio { get; private set; }
        public int Grade { get; private set; }

        //<period, <type,idList> >
        public Dictionary<int, Dictionary<int, List<int>>> PeriodTypeDic { get; private set; }

        public DevilTrainingRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Type = data.GetInt("Type");
            Param = data.GetString("Param");
            Ratio = data.GetInt("Ratio");
            Grade = data.GetInt("Grade");

            InitPeriodTypeDic(Id, Period, Type);
        }
        public void InitPeriodTypeDic(int id, int period, int type)
        {
            List<int> idList = new List<int>();
            Dictionary<int, List<int>> typeDic = new Dictionary<int, List<int>>();
            if (!PeriodTypeDic.TryGetValue(period, out typeDic))
            {
                PeriodTypeDic.Add(period, typeDic);
                if (!typeDic.TryGetValue(type, out idList))
                {
                    typeDic.Add(type, idList);
                }
                else
                {
                    if (!idList.Contains(id))
                    {
                        idList.Add(id);
                    }
                }
            }
            else
            {
                if (!typeDic.TryGetValue(type, out idList))
                {
                    typeDic.Add(type, idList);
                }
                else
                {
                    if (!idList.Contains(id))
                    {
                        idList.Add(id);
                    }
                }
            }
        }

        public List<int> GetRewardIdList(int period, int type)
        {
            List<int> idList;
            Dictionary<int, List<int>> typeDic;
            if (PeriodTypeDic.TryGetValue(period, out typeDic))
            {
                if(typeDic.TryGetValue(type, out idList))
                {
                    return idList;
                }
            }
            return null;
        }

    }
    public class DevilTrainingCumulativeRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Point { get; private set; }
        public string Param { get; private set; }

        //<period, idList >
        public Dictionary<int, List<int>> PeriodDic { get; private set; }

        public DevilTrainingCumulativeRewardModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Point = data.GetInt("Point");
            Param = data.GetString("Param");

            InitPeriodDic(Id, Period);
        }
        public void InitPeriodDic(int id, int period)
        {
            List<int> idList = new List<int>();
            if (!PeriodDic.TryGetValue(period, out idList))
            {
                PeriodDic.Add(period, idList);
            }
            else
            {
                if (!idList.Contains(id))
                {
                    idList.Add(id);
                }
            }
        }

    }

    public class DevilTrainingBuffModel
    {
        public int Id { get; private set; }
        public int Point { get; private set; }
        public int Before { get; private set; }
        public int After { get; private set; }
        public int CurrentTimes { get; private set; }


        public DevilTrainingBuffModel(Data data)
        {
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            Point = data.GetInt("Point");
            Before = data.GetInt("Before");
            After = data.GetInt("After");
            Before = data.GetInt("Before");
            CurrentTimes = data.GetInt("CurrentTimes");
        }
    }

    public class DevilTrainingInfo
    {
        public int Period { get; set; }

        public List<int> FirstRewardsList = new List<int>();
        public List<int> SecondRewardsList = new List<int>();
        public List<int> ThirdRewardsList = new List<int>();
        public List<int> fourthRewardsList = new List<int>();
        public List<int> receivePointRewardsList = new List<int>();
        public int Point { get; set; }
        public int BuffId { get; set; }

    }
}
