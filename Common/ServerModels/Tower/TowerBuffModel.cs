using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class TowerBuffModel
    {
        public int Id { get; private set; }
        public int Quality { get; private set; }
        public int BuffId { get; private set; }
        public int Weight { get; private set; }
        public TowerBuffLimit JobLimit { get; private set; }
        public int LimitParam { get; private set; }//当JobKinit为Hero时候该字段填写heroid
        public TowerEventType EventType { get; private set; }
        public int EventParam { get; private set; }

        public TowerEventType EventType1 { get; private set; }
        public int EventParam1 { get; private set; }

        public Data Data { get; private set; }

        public TowerBuffModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Quality = data.GetInt("Quality");
            BuffId = data.GetInt("BuffId");
            Weight = data.GetInt("Weight");
            JobLimit = (TowerBuffLimit)data.GetInt("JobLimit");
            LimitParam = data.GetInt("LimitParam");
            EventType = (TowerEventType)data.GetInt("EventType");
            EventParam = data.GetInt("EventParam");

            EventType1 = (TowerEventType)data.GetInt("EventType1");
            EventParam1 = data.GetInt("EventParam1");
        }
    }
}
