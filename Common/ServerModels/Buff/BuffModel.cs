using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class BuffModel
    {
        public int Id
        { get; private set; }

        public string Name
        { get; private set; }

        public BuffOverlayType OverlayType
        { get; private set; }

        public BuffType BuffType
        { get; private set; }

        public BuffRefuseReplace RefuseReplaceType
        { get; private set; }

        public BuffSpecConType SpecConType
        { get; private set; }

        public bool Debuff
        { get; private set; }

        public bool CleanUp
        { get; private set; }

        public bool Dispel
        { get; private set; }

        public TriggerMessageType MessageType
        { get; private set; }

        //参数说明
        //伤害	m
        public KeyValuePair<float, float> M
        { get; private set; }

        //半径	r
        public float R
        { get; private set; }

        //时间	s
        public KeyValuePair<float, float> S
        { get; private set; }

        //概率	x, 10000代表概率必然事件
        public KeyValuePair<float, float> X
        { get; private set; }

        //直线距离	d
        public float D
        { get; private set; }

        //回复量	n
        public KeyValuePair<float, float> N
        { get; private set; }

        // 间隔 如每个deltaTime 回复n
        public float DeltaTime
        { get; private set; }

        //其他用数字的地方	通用数值c
        public KeyValuePair<float, float> C
        { get; private set; }

        //特殊条件参数
        public float SpecParam
        { get; private set; } 

        public bool ControlledBuff
        { get; private set; }

        public bool ShieldBuff
        { get; private set; }

        //受属性影响
        public NatureType NatureType
        { get; private set; }

        //属性加成半分比
        public int NatureRatio
        { get; private set; }

        //是否通知前端
        public bool Notify
        { get; private set; }

        //是否来自于治疗技能
        public bool DispatchCureSKillMsg
        { get; private set; }

        //最大叠加次数
        public int MaxPileNum
        { get; private set; }

        public BuffModel(Data data)
        {
            Id = data.ID;
            Name = data.Name;
            OverlayType = (BuffOverlayType)(data.GetInt("OverlayType"));
            BuffType = (BuffType)(data.GetInt("BuffType"));
            RefuseReplaceType = (BuffRefuseReplace)(data.GetInt("RefuseReplaceType"));
            SpecConType = (BuffSpecConType)(data.GetInt("SpecConType"));

            Debuff = data.GetBoolean("Debuff");
            CleanUp = data.GetBoolean("CleanUp");
            Dispel = data.GetBoolean("Dispel");
            MessageType = (TriggerMessageType)data.GetInt("MessageType");

            M = StringSplit.ParseToFloatPair(data.GetString("m"));
            R = data.GetFloat("r");
            S = StringSplit.ParseToFloatPair(data.GetString("s"));
            X = StringSplit.ParseToFloatPair(data.GetString("x"));
            D = data.GetFloat("d");
            DeltaTime = data.GetFloat("DeltaTime");
            N = StringSplit.ParseToFloatPair(data.GetString("n"));
            C = StringSplit.ParseToFloatPair(data.GetString("c"));
            SpecParam = data.GetFloat("SpecParam");

            int nature, ratio;
            string[] arr = data.GetString("NatureRatio").Split(':');
            if (arr.Length == 2 && int.TryParse(arr[0], out nature) && int.TryParse(arr[1], out ratio))
            {
                NatureType = (NatureType)nature;
                NatureRatio = ratio;
            }

            Notify = data.GetBoolean("Notify");
            DispatchCureSKillMsg = data.GetBoolean("DispatchCureSKillMsg");
            MaxPileNum = data.GetInt("MaxPileNum");


            if (BuffType == BuffType.Dizzy || BuffType == BuffType.Fixed || BuffType == BuffType.Disarm || BuffType == BuffType.Silent)
            {
                ControlledBuff = true;
            }

            if(BuffType == BuffType.Shield || BuffType == BuffType.Shield_Spider || 
                BuffType == BuffType.Shield_WhiteTiger_Ally || BuffType == BuffType.Shield_WhiteTiger_Self)
            {
                ShieldBuff = true;
            }
        }

    }
}
