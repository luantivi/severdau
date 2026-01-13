using DataProperty;

namespace ServerModels
{
    public class SpaceTimeRecycleHeroRewards
    {
        public int Id { get; private set; }
        public string SSRHeroRewards = string.Empty;
        public string SRHeroRewards = string.Empty;
        public string RHeroRewards = string.Empty;
        public string NHeroRewards = string.Empty;

        public SpaceTimeRecycleHeroRewards(Data data)
        {
            Id = data.ID;
            SSRHeroRewards = data.GetString("SSRHeroRewards");
            SRHeroRewards = data.GetString("SRHeroRewards");
            RHeroRewards = data.GetString("RHeroRewards");
            NHeroRewards = data.GetString("NHeroRewards");
        }

        public string GetRecycleHeroRewards(int quality)
        {
            string rewards = string.Empty;

            switch (quality)
            {
                case 2:
                    rewards = SSRHeroRewards;
                    break;
                case 3:
                    rewards = SRHeroRewards;
                    break;
                case 4:
                    rewards = RHeroRewards;
                    break;
                case 5:
                    rewards = NHeroRewards;
                    break;
                default:
                    break;
            }
            
            return rewards;
        }
    }
}