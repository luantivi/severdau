using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;

namespace ServerModels
{
    public class ZoneNPCModel
    {
        public int Id { get; private set; }
        public int NpcId { get; private set; }
        public int ZoneId { get; private set; }
        public NPCType NPCType { get; private set; }
        public float PosX { get; private set; }
        public float PosY { get; private set; }
        public int Angle { get; private set; }
        public float FlyPosX { get; private set; }
        public float FlyPosY { get; private set; }
        public int FlyAngle { get; private set; }
        public Data Data { get; private set; }

        public Dictionary<string, string> Params = new Dictionary<string, string>();

        public ZoneNPCModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;
            this.NpcId = data.GetInt("NpcId");
            this.ZoneId = data.GetInt("ZoneId");
            this.NPCType = (NPCType)data.GetInt("Type");
            this.PosX = data.GetFloat("PosX");
            this.PosY = data.GetFloat("PosZ");
            this.Angle = data.GetInt("Angle");
            this.FlyPosX = data.GetFloat("FlyPosX");
            this.FlyPosY = data.GetFloat("FlyPosY");
            this.FlyAngle = data.GetInt("FlyAngle");

            //传送
            LoadParams(data.GetString("param"));
        }

        public void LoadParams(string paramString)
        {
            string[] param = paramString.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in param)
            {
                string[] split = item.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                if (split.Length > 1)
                {
                    Params[split[0]] = split[1];
                }
            }
        }
    }
}
