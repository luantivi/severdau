using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RewardsModel
    {

        List<int[]> currenciesList = new List<int[]>();

        public List<int[]> CurrenciesList
        {
            get { return currenciesList; }
            set { currenciesList = value; }
        }

        List<int[]> itemLsit = new List<int[]>();

        public List<int[]> ItemLsit
        {
            get { return itemLsit; }
            set { itemLsit = value; }
        }

        List<int[]> cardLsit = new List<int[]>();

        public List<int[]> CardLsit
        {
            get { return cardLsit; }
            set { cardLsit = value; }
        }

        List<int[]> petLsit = new List<int[]>();

        public List<int[]> PetLsit
        {
            get { return petLsit; }
            set { petLsit = value; }
        }

        List<int[]> mountsLsit = new List<int[]>();

        public List<int[]> MountsLsit
        {
            get { return mountsLsit; }
            set { mountsLsit = value; }
        }

        List<int[]> allRewards = new List<int[]>();

        public List<int[]> AllRewards
        {
            get { return allRewards; }
            set { allRewards = value; }
        }
    }
}
