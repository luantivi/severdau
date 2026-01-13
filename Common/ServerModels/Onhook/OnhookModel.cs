using System;
using DataProperty;

namespace ServerModels
{
    public class OnhookModel
    {
        public int Id { get; private set; }
        public int TaskId { get; private set; }
        public int DungeonId { get; private set; }
        public int NextDungeonId { get; private set; }

        public Data Data { get; private set; }

        public OnhookModel(Data data)
        {
            this.Data = data;
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            DungeonId = data.GetInt("DungeonId");
            TaskId = data.GetInt("TaskId");
            NextDungeonId = data.GetInt("NextDungeonId");
        }
    }

    public class TimeLimitHookModel
    {
        public Data Data { get; private set; }
        public int Id => Data.ID;

        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }

        public TimeLimitHookModel(Data data)
        {
            Data = data;

            string startTime = data.GetString("Start");
            if (!string.IsNullOrEmpty(startTime))
            {
                StartTime = DateTime.Parse(startTime);
            }
            else
            {
                StartTime = DateTime.MinValue;
            }

            string endTime = data.GetString("End");
            if (!string.IsNullOrEmpty(endTime))
            {
                EndTime = DateTime.Parse(endTime);
            }
            else
            {
                EndTime = DateTime.MinValue;
            }
        }

    }
}
