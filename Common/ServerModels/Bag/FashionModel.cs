using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnumerateUtility;

namespace ServerModels
{
    public class FashionModel
    {
        public int Id { get; set; }
        public  MainType MainType { get; set; }
        public int TypeId { get; set; }
        public Data Data { get; set; }

        public int SonType { get; set; }
    }
}
