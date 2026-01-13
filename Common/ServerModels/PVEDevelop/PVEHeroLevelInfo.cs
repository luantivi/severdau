using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PVEHeroLevelInfo
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private int heroId;

        public int HeroId
        {
            get { return heroId; }
            set { heroId = value; }
        }
        private string heroName;

        public string HeroName
        {
            get { return heroName; }
            set { heroName = value; }
        }
        private int level;

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        private int gold;

        public int Gold
        {
            get { return gold; }
            set { gold = value; }
        }
        private Dictionary<int, int> material = new Dictionary<int, int>();

        public Dictionary<int, int> Material
        {
            get { return material; }
            set { material = value; }
        }

        private int enhanceRatio;

        public int EnhanceRatio
        {
            get { return enhanceRatio; }
            set { enhanceRatio = value; }
        }


    }
}
