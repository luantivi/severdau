using DataProperty;

namespace ServerModels
{
    public class SoulRingResolveModel
    {
        public int MinYear { get; private set; }
        public int MaxYear { get; private set; }
        public string Result { get; private set; }
        public Data Data { get; private set; }

        public SoulRingResolveModel(Data data)
        {
            MinYear = data.GetInt("MinYear");
            MaxYear = data.GetInt("MaxYear");
            Result = data.GetString("Result");

            this.Data = data;
        }
    }
}

