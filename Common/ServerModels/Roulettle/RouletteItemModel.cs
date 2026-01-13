using System;
using DataProperty;
using System.Collections.Generic;
using CommonUtility;
using EnumerateUtility;

namespace ServerModels
{
    public class RouletteItemModel
    {
        public int Period { get; }
        public int Pool { get; }
        public int Weight { get; }
        public int RandomWeight { get; }
        public int Score { get; }
        public RouletteActionType ActionType { get; }
        public int ActionParam { get; }

        public Data Data { get; }

        public int Id => Data.ID;
        public string Reward => Data.GetString("Reward");

        public RouletteItemModel(Data data)
        {
            Data = data;
            Period = data.GetInt("Period");
            Pool = data.GetInt("Pool");
            Weight = data.GetInt("Weight");
            RandomWeight = data.GetInt("RandomWeight");
            Score = data.GetInt("Score");
            ActionType = (RouletteActionType)data.GetInt("ActionType");
            ActionParam = data.GetInt("ActionParam");
        }
    }


    public class RoulettePiePool
    {
        private Dictionary<int, RouletteItemModel> models = new Dictionary<int, RouletteItemModel>();
        public int Pool { get; }
        public int Weight { get; private set; }

        public RoulettePiePool(int pool)
        {
            Pool = pool;
        }

        public void Add(RouletteItemModel model)
        {
            Weight += model.Weight;
            models.Add(model.Id, model);
        }

        public RouletteItemModel Random()
        {
            int weight = RAND.Range(0, Weight);
            foreach (var model in models)
            {
                if (weight <= model.Value.Weight) return model.Value;

                weight -= model.Value.Weight;
            }

            return null;
        }
    }
}
