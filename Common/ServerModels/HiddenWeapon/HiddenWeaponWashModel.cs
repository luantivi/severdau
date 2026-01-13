using System.Collections.Generic;
using System.Linq;
using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class HiddenWeaponWashModel
    {
        public int Id { get; }
        public NatureType NatureType { get; }
        public int NatureValue { get; }
        public int Weight { get; }
        public int Pool { get; }
        public int BattlePower { get; }

        public HiddenWeaponWashModel(Data data)
        {
            Id = data.ID;
            Pool = data.GetInt("Pool");
            NatureType = (NatureType) data.GetInt("NatureType");
            NatureValue = data.GetInt("NatureValue");
            Weight = data.GetInt("Weight");
            BattlePower = data.GetInt("BattlePower");
        }
    }

    public class HiddenWeaponStarWashPool
    {
        private SortedDictionary<int, int> poolWeight = new SortedDictionary<int, int>();
        public int Star { get; private set; }
        public int Weight { get; private set; }
        public int MaxPool { get; private set; }

        public HiddenWeaponStarWashPool(int star)
        {
            Star = star;
        }

        public void Add(int pool, int weight)
        {
            poolWeight.Add(pool, weight);
            Weight += weight;
            if (weight > 0 && pool > MaxPool)
            {
                MaxPool = pool;
            }
        }

        //根据星级随机一个池子
        public int RandomPool()
        {
            int weight = RAND.Range(0, Weight);

            foreach (var pool in poolWeight)
            {
                if (weight < pool.Value) return pool.Key;

                weight -= pool.Value;
            }

            return poolWeight.Keys.FirstOrDefault();
        }
    }

    public class HiddenWeaponWashPool
    {
        private SortedDictionary<int, HiddenWeaponWashModel> washModels = new SortedDictionary<int, HiddenWeaponWashModel>();

        public int Pool { get; private set; }
        public int Weight { get; private set; }

        public HiddenWeaponWashPool(int pool)
        {
            Pool = pool;
        }

        public void Add(HiddenWeaponWashModel model)
        {
            Weight += model.Weight;
            washModels.Add(model.Id, model);
        }

        //随机一条属性
        public HiddenWeaponWashModel Random()
        {
            int weight = RAND.Range(0, Weight);

            foreach (var pool in washModels)
            {
                if (weight < pool.Value.Weight) return pool.Value;

                weight -= pool.Value.Weight;
            }

            return washModels.Values.FirstOrDefault();
        }
    }
}
