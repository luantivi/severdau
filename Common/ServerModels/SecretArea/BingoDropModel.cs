using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataProperty;

namespace ServerModels
{
    public class BingoDropModel
    {
        public int Id { get; private set; }
        public int Tire { get; private set; }
        public Data Data { get; private set; }


        public BingoDropModel(Data data)
        {
            Id = data.ID;
            Data = data;
            Tire = data.GetInt("Tire");
        }
    }

}
