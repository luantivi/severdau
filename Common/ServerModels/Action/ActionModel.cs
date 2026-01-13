using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using CommonUtility;

namespace ServerModels
{
    public class ActionModel
    {
        public int Id { get; private set; }
        public ActionMainType ActionMainType { get; private set; }
        public int CurrStep { get; private set; }
        public ActionFrequence ActionFrequence { get; private set; }
        public ActionType ActionType { get; private set; }
        public int Param1 { get; private set; }
        public int Param2 { get; private set; }
        public int Limit { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public int SdkAction { get; private set; }
        public List<int> SdkActionParam { get; private set; }

        public ActionModel(Data data)
        {
            BindData(data);
        }

        public void BindData(Data data)
        {
            Id = data.ID;
            ActionMainType = (ActionMainType)data.GetInt("ActionMainType");
            CurrStep = data.GetInt("CurrStep");
            ActionFrequence = (ActionFrequence)data.GetInt("Frequence");
            ActionType = (ActionType)data.GetInt("ActionType");
            Param1 = data.GetInt("Param1");
            Param2 = data.GetInt("Param2");
            Limit = data.GetInt("Limit");
            if (Limit == 0)
            {
                Limit = 9999999;
            }

            string startTime = data.GetString("StartTime");
            string endTime = data.GetString("EndTime");
            StartTime = string.IsNullOrEmpty(startTime) ? DateTime.MinValue : DateTime.Parse(startTime);
            EndTime = string.IsNullOrEmpty(endTime) ? DateTime.MaxValue : DateTime.Parse(endTime);

            SdkAction = data.GetInt("SdkAction");
            string param = data.GetString("SdkActionParam");
            if (!string.IsNullOrEmpty(param))
            {
                SdkActionParam = param.ToList('|');
            }
        }

        public bool IsResetAble()
        {
            switch (ActionFrequence)
            {
                case ActionFrequence.Daily:
                case ActionFrequence.Weekly:
                case ActionFrequence.Monthly:
                    return true;
                default: return false;
            }
        }
    }
}
