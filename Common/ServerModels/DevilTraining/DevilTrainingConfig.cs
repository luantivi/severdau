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
        public int ConsecutiveCount { get; private set; }
        public string SuperRewardNumRatio { get; private set; }
        public string HighRewardNumRatio { get; private set; }
        public string MidRewardNumRatio { get; private set; }

        public Dictionary<int, int> SuperRewardNumRatioDic { get; private set; }
        public Dictionary<int, int> HighRewardNumRatioDic { get; private set; }
        public Dictionary<int, int> MidRewardNumRatioDic { get; private set; }

        public int SuperRewardMaxNum { get; private set; }
        public int HighRewardMaxNum { get; private set; }
        public int MidRewardMaxNum { get; private set; }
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
            ConsecutiveCount = data.GetInt("ConsecutiveCount");
            SuperRewardMaxNum = data.GetInt("SuperRewardMaxNum");
            HighRewardMaxNum = data.GetInt("HighRewardMaxNum");
            MidRewardMaxNum = data.GetInt("MidRewardMaxNum");
            SuperRewardNumRatio = data.GetString("SuperRewardNumRatio");
            HighRewardNumRatio = data.GetString("HighRewardNumRatio");
            MidRewardNumRatio = data.GetString("MidRewardNumRatio");

            InitSuperRewardNumRatio(SuperRewardNumRatio);
            InitHighRewardNumRatio(HighRewardNumRatio);
            InitMidRewardNumRatio(MidRewardNumRatio);
        }
        

        public void InitSuperRewardNumRatio(string SuperRewardNumRatio)
        {
            if (!string.IsNullOrEmpty(SuperRewardNumRatio))
            {
                SuperRewardNumRatioDic = new Dictionary<int, int>();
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
                HighRewardNumRatioDic = new Dictionary<int, int>();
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
            MidRewardNumRatioDic = new Dictionary<int, int>();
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

        }
        

       

    }
    public class DevilTrainingCumulativeRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Point { get; private set; }
        public string Param { get; private set; }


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
        }
        

    }

    public class DevilTrainingBuffModel
    {
        public int Id { get; private set; }
        public int Point { get; private set; }
        public int Before { get; private set; }
        public int After { get; private set; }
        public int CurrentTimes { get; private set; }

        public int Probability { get; private set; }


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
            Probability = data.GetInt("Probability");
        }
    }

    public class DevilTrainingInfo
    {
        public int Period { get; set; }

        //key:index,value:Id
        public Dictionary<int, int> FirstRewardsDic = new Dictionary<int, int>();
        public Dictionary<int, int> SecondRewardsDic = new Dictionary<int, int>();
        public Dictionary<int, int> ThirdRewardsDic = new Dictionary<int, int>();
        public Dictionary<int, int> FourthRewardsDic = new Dictionary<int, int>();
        public List<int> ReceivePointRewardsList = new List<int>();
        public int Point { get; set; }
        public int BuffId { get; set; }
        public int Type { get; set; }

    }
}
