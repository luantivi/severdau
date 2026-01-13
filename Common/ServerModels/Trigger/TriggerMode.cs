using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class TriggerModel
    {
        public int Id
        { get; private set; }

        public string Name
        { get; private set; }

        public TriggerMessageType MessageType
        { get; private set; }

        public TriggerCondition TriggerCondition_1
        { get; private set; }

        public string ConditionParam_1
        { get; private set; }

        public TriggerCondition TriggerCondition_2
        { get; private set; }

        public string ConditionParam_2
        { get; private set; }

        public TriggerCondition TriggerCondition_3
        { get; private set; }

        public string ConditionParam_3
        { get; private set; }

        public TriggerConditionCombine ConditionCombine
        { get; private set; }

        public KeyValuePair<float, float> Probability
        { get; private set; }

        public TriggerHandleFrequence HandleFrequence
        { get; private set; }

        public TriggerHandlerType HandlerType_1
        { get; private set; }
        public string HandlerParam_1
        { get; private set; }

        public TriggerHandlerType HandlerType_2
        { get; private set; }
        public string HandlerParam_2
        { get; private set; }

        public TriggerHandlerType HandlerType_3
        { get; private set; }
        public string HandlerParam_3
        { get; private set; }
        public bool IsOnly { get; set; }

        public float EffectiveTime
        { get; private set; }
        public float CoolDowns
        { get; private set; }
        public TriggerModel(Data data)
        {
            Id = data.ID;
            Name = data.Name;
            MessageType = (TriggerMessageType)(data.GetInt("MessageType"));

            TriggerCondition_1 = (TriggerCondition)(data.GetInt("TriggerCondition_1"));
            ConditionParam_1 = data.GetString("ConditionParam_1");
            TriggerCondition_2 = (TriggerCondition)(data.GetInt("TriggerCondition_2"));
            ConditionParam_2 = data.GetString("ConditionParam_2");
            TriggerCondition_3 = (TriggerCondition)(data.GetInt("TriggerCondition_3"));
            ConditionParam_3 = data.GetString("ConditionParam_3");
            ConditionCombine = (TriggerConditionCombine)(data.GetInt("ConditionCombine"));

            Probability = StringSplit.ParseToFloatPair(data.GetString("Probability"));
            HandleFrequence = (TriggerHandleFrequence)(data.GetInt("HandleFrequence"));
            HandlerType_1 = (TriggerHandlerType)(data.GetInt("HandlerType_1"));
            HandlerParam_1 = data.GetString("HandlerParam_1");

            HandlerType_2 = (TriggerHandlerType)(data.GetInt("HandlerType_2"));
            HandlerParam_2 = data.GetString("HandlerParam_2");

            HandlerType_3 = (TriggerHandlerType)(data.GetInt("HandlerType_3"));
            HandlerParam_3 = data.GetString("HandlerParam_3");

            EffectiveTime = data.GetFloat("EffectiveTime");
            CoolDowns = data.GetFloat("CoolDowns");
            //IsOnly = data.GetBoolean("IsOnly");
        }
    }
}
