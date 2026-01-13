using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RewardResult
    {
        public Dictionary<int, HeroInfo> Heros = new Dictionary<int, HeroInfo>();
        public Dictionary<int, int> HeroCurrencies = new Dictionary<int, int>();
        public Dictionary<int, int> Currencies = new Dictionary<int, int>();
        public Dictionary<int, Counter> Counters = new Dictionary<int, Counter>();
        public int TaskId = 0;
        public Dictionary<int, int> WarehouseCurrencies = new Dictionary<int, int>();
    }
}
