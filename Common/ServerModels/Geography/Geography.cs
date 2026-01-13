using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class Geography
    {
        /// <summary>
        /// 经度
        /// </summary>
        private double longitude = 0;
        public double Longitude
        {
            get { return longitude; }
            set { longitude = value; }
        }

        /// <summary>
        /// 纬度
        /// </summary>
        private double latitude = 0;
        public double Latitude
        {
            get { return latitude; }
            set { latitude = value; }
        }

        /// <summary>
        /// GeoHash 
        /// </summary>
        private string geoHashStr;
        public string GeoHashStr
        {
            get{ return geoHashStr;    }
            set{ geoHashStr = value;   }
        }

    }
}
