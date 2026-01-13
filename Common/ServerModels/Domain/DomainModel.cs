using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class DomainModel
    {
        public int Id { get; private set; }
        public DomainTargetType TargetType { get; private set; }
        public DomainEventType EventType { get; private set; }
        public int EventParam { get; private set; }
        public DomainEventType EventType1 { get; private set; }
        public int EventParam1 { get; private set; }
        public DomainEventType EventType2 { get; private set; }
        public int EventParam2 { get; private set; }
        public Data Data { get; private set; }

        public DomainModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;
            this.TargetType = (DomainTargetType)data.GetInt("TargetType");
            this.EventType = (DomainEventType)data.GetInt("EventType");
            this.EventParam = data.GetInt("EventParam");
            this.EventType1 = (DomainEventType)data.GetInt("EventType1");
            this.EventParam1 = data.GetInt("EventParam1");
            this.EventType2 = (DomainEventType)data.GetInt("EventType2");
            this.EventParam2 = data.GetInt("EventParam2");
        }
    }
}

