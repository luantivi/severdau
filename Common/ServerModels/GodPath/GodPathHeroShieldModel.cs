using DataProperty;

namespace ServerModels
{
    public class GodPathHeroShieldModel
    {
        public int Id { get; private set; }
        public int HeroId { get; private set; }
        public int Level { get; private set; }
        public int StepsLevel { get; private set; }
        public int Shield { get; private set; }

        public void Init(Data data)
        {
            Id = data.ID;
            HeroId = data.GetInt("HeroId");
            Level = data.GetInt("Level");
            StepsLevel = data.GetInt("StepsLevel");
            Shield = data.GetInt("Shield");
        }
    }
}
