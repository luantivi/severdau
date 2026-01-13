using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TurntableManagerModel
    {
        private int totalWeight = 0;

        public int TotalWeight
        {
            get { return totalWeight; }
            set { totalWeight = value; }
        }

        private int totalWeight1 = 0;

        public int TotalWeight1
        {
            get { return totalWeight1; }
            set { totalWeight1 = value; }
        }

        private int totalWeight2 = 0;

        public int TotalWeight2
        {
            get { return totalWeight2; }
            set { totalWeight2 = value; }
        }

        private int totalWeight3 = 0;

        public int TotalWeight3
        {
            get { return totalWeight3; }
            set { totalWeight3 = value; }
        }

        private List<TurntableItemModel> items = new List<TurntableItemModel>();

        public List<TurntableItemModel> Items
        {
            get { return items; }
            set { items = value; }
        }
    }

    public class TurntableItemModel
    {
        public int Id { get; set; }
        public int Weight { get; set; }
        public int Weight1 { get; set; }
        public int Weight2 { get; set; }
        public int Weight3 { get; set; }
        public int Group { get; set; }
        public int ItemId { get; set; }
        public int Num { get; set; }
        public int IsAnnounce { get; set; }
        public int Limit { get; set; }
        public int VipLevel { get; set; }
        public int ShowInPanel { get; set; }
    }

    public class TurntableModel
    {
        public DateTime TurntableStart { get; set; }
        public DateTime TurntableEnd { get; set; }
        public int NormalCost { get; set; }
        public int AdvancedCost { get; set; }

        private Dictionary<int, TurntableManagerModel> managers = new Dictionary<int, TurntableManagerModel>();
        public Dictionary<int, TurntableManagerModel> Managers
        {
            get { return managers; }
            set { managers = value; }
        }
    }

    public class DiamondTurntableModel
    {
        public DateTime DiamondTurntableStart { get; set; }
        public DateTime DiamondTurntableEnd { get; set; }
        public int NormalDiamondCost { get; set; }
        public int AdvancedDiamondCost { get; set; }
        public int AdvancedDiamondDiscount { get; set; }
        public int NormalDiamondDiscount { get; set; }

        public Dictionary<int, int> NormalDiamondCostSingle = new Dictionary<int, int>();
        public Dictionary<int, int> AdvancedDiamondCostSingle = new Dictionary<int, int>();

        private Dictionary<int, TurntableManagerModel> managers = new Dictionary<int, TurntableManagerModel>();
        public Dictionary<int, TurntableManagerModel> Managers
        {
            get { return managers; }
            set { managers = value; }
        }
    }
}
