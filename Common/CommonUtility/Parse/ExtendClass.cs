using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public static class ExtendClass
    {
        public static uint GetHigh(this ulong num)
        {
            return (uint)(num >> 32); 
        }

        public static uint GetLow(this ulong num)
        {
            return (uint)(num & 0xFFFFFFFF);
        }

        public static ulong GetUInt64(uint high, uint low)
        {
            return (((ulong)high) << 32) | low;
        }

       
    }
}
