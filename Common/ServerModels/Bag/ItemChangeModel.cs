using DataProperty;
using System;

namespace ServerModels.Bag
{
    public class ItemChangeModel
    {
        public int Id { get; private set; }
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public string Reward { get; private set; }

        public ItemChangeModel(Data data)
        {
            Id = data.ID;

            string stratStr = data.GetString("Start");
            if (string.IsNullOrEmpty(stratStr))
            {
                Start = DateTime.MinValue;
            }
            else
            {
                Start = DateTime.Parse(stratStr);
            }

            string endStr = data.GetString("End");
            if (string.IsNullOrEmpty(endStr))
            {
                End = DateTime.MaxValue;
            }
            else
            {
                End = DateTime.Parse(endStr);
            }
            Reward = data.GetString("Reward");
        }


        public bool CheckTime(DateTime time)
        {
            if (Start<= time && time <= End)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

