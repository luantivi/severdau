using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetFoodModel
    {      
        public float ShapeChange { get; private set; }
        public int AddSatiety { get; private set; }

        public PetFoodModel(Data data)
        {
            ShapeChange = data.GetFloat("ShapeChange");
            AddSatiety = data.GetInt("AddSatiety");
        }
    }

    public class PetSatietyModel
    {
        public int Id { get; private set; }
        public int MinSatiety { get; private set; }
        public int MaxSatiety { get; private set; }
        public int NatureBonusRatio { get; private set; }
        public int DeclinePerHour { get; private set; }
        public int ProtectionTime { get; private set; }

        public PetSatietyModel(Data data)
        {
            Id = data.ID;
            MinSatiety = data.GetInt("MinSatiety");
            MaxSatiety = data.GetInt("MaxSatiety");
            NatureBonusRatio = data.GetInt("NatureBonusRatio");
            DeclinePerHour = data.GetInt("DeclinePerHour");
            ProtectionTime = data.GetInt("ProtectionTime");
        }
    }
}
