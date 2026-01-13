using DataProperty;

namespace ServerModels
{
    public class NPCModel
    {
        public int Id { get; private set; }
        public int NeedForward { get; private set; }
        public float Radius { get; private set; }
        public Data Data { get; private set; }

        public NPCModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;
            this.NeedForward = data.GetInt("NeedForward");
            this.Radius = data.GetFloat("Radius");
        }
    }
}
