using System;
using System.Collections.Generic;

namespace CommonUtility
{
    public class NatureItem
    {
        private Int64 value = 0;
        /// <summary>
        /// 当前值
        /// </summary>
        public Int64 Value
        {
            get
            {
                return value;
            }
        }

        private Int64 baseValue = 0;
        /// <summary>
        /// 基础加成值
        /// </summary>
        public Int64 BaseValue
        {
            get
            {
                return baseValue;
            }
        }

        private Int64 addedValue = 0;
        /// <summary>
        /// 增加值
        /// </summary>
        public Int64 AddedValue
        {
            get
            {
                return addedValue;
            }
        }

        private int baseRatio = 0;
        /// <summary>
        /// 基础加成比例
        /// </summary>
        public int Ratio
        {
            get
            {
                return baseRatio;
            }
        }

        public void SetValue(Int64 value, Int64 addValue, int ratio)
        {
            baseValue = value;
            baseRatio = ratio;
            addedValue = addValue;
            SetNewValue();
        }

        /// <summary>
        /// 基础赋值
        /// </summary>
        /// <param name="value"></param>
        public void SetBaseValue(Int64 value)
        {
            baseValue = value;
            SetNewValue();
        }

        /// <summary>
        /// 增加值
        /// </summary>
        /// <param name="value"></param>
        public void SetAddedValue(Int64 value)
        {
            addedValue = value;
            SetNewValue();
        }

        ///// <summary>
        ///// 基础加成
        ///// </summary>
        ///// <param name="ratio"></param>
        //public void SetRatio(int ratio)
        //{
        //    baseRatio = ratio;
        //    SetNewValue();
        //}
        /// <summary>
        /// 增长
        /// </summary>
        /// <param name="value"></param>
        public void AddBaseValue(Int64 value)
        {
            baseValue += value;
            SetNewValue();
        }
        /// <summary>
        /// 增长
        /// </summary>
        /// <param name="value"></param>
        public void AddAddedValue(Int64 value)
        {
            addedValue += value;
            SetNewValue();
        }
        /// <summary>
        /// 增长比例
        /// </summary>
        /// <param name="ratio"></param>
        public void AddRatio(int ratio)
        {
            baseRatio += ratio;
            SetNewValue();
        }

        private void SetNewValue()
        {
            // 计算加成
            float tempValue = 0;
            if (Ratio > 0)
            {
                tempValue = 1 + baseValue * (Ratio * 0.0001f);
            }
            value = baseValue + (long)tempValue + addedValue;
        }

        public NatureItem Clone()
        {
            NatureItem item = new NatureItem();
            item.baseValue = baseValue;
            item.baseRatio = baseRatio;
            item.addedValue = addedValue;
            item.value = value;
            return item;
        }

        public override string ToString()
        {

            return "baseValue " + baseValue + " baseRatio " + baseRatio + " addValue " + addedValue; ;
        }
    }
    public class Natures
    {

        private Dictionary<NatureType, NatureItem> natureList = new Dictionary<NatureType, NatureItem>();     

        public Dictionary<NatureType, NatureItem> GetNatureList()
        {
            return natureList;
        }

        public Natures Clone()
        {
            Natures natures = new Natures();
            Dictionary<NatureType, NatureItem> natureList = new Dictionary<NatureType, NatureItem>();
            foreach (var item in this.natureList)
            {
                natureList.Add(item.Key, item.Value.Clone());
            }
            natures.natureList = natureList;

            return natures;
        }

        // 清空属性
        public void Clear()
        {
            natureList.Clear();
        }

        public NatureItem GetNature(NatureType type)
        {
            NatureItem item;
            natureList.TryGetValue(type, out item);
            return item;
        }

        public void SetNewNature(NatureType type, Int64 value, Int64 addValue, int ratio)
        {
            NatureItem nature = new NatureItem();
            nature.SetValue(value, addValue, ratio);
            AddNewNature(type, nature);
        }

        private void AddNewNature(NatureType type, NatureItem nature)
        {
            natureList.Add(type, nature);
        }

        public Int64 GetNatureValue(NatureType key)
        {
            Int64 value = 0;
            NatureItem item = GetNature(key);
            if (item != null)
            {
                value = item.Value;
                if (value < 0)
                {
                    return 0;
                }
            }
            return value;
        }

        public void AddNatureRatio(NatureType key, int ratio)
        {
            NatureItem item = GetNature(key);
            if (item != null)
            {
                item.AddRatio(ratio);
            }
            else
            {
                SetNewNature(key, 0, 0, ratio);
            }
        }

        //public void SetNatureRatio(NatureType key, int ratio)
        //{
        //    NatureItem item = GetNature(key);
        //    if (item != null)
        //    {
        //        item.SetRatio(ratio);
        //    }
        //    else
        //    {
        //        SetNewNature(key, 0, 0, ratio);
        //    }
        //}

        //public int GetNatureRatio(NatureType key)
        //{
        //    int ratio = 0;
        //    NatureItem item = GetNature(key);
        //    if (item != null)
        //    {
        //        ratio = item.Ratio;
        //    }
        //    return ratio;
        //}

        public void AddNatureBaseValue(NatureType key, Int64 value)
        {
            NatureItem item = GetNature(key);
            if (item != null)
            {
                item.AddBaseValue(value);
            }
            else
            {
                SetNewNature(key, value, 0, 0);
            }
        }

        public void SetNatureBaseValue(NatureType key, Int64 value)
        {
            NatureItem item = GetNature(key);
            if (item != null)
            {
                item.SetBaseValue(value);
            }
            else
            {
                SetNewNature(key, value, 0, 0);
            }
        }

        public Int64 GetNatureBaseValue(NatureType key)
        {
            Int64 value = 0;
            NatureItem item = GetNature(key);
            if (item != null)
            {
                value = item.BaseValue;
            }
            return value;
        }

        public void AddNatureAddedValue(NatureType key, Int64 value)
        {
            NatureItem item = GetNature(key);
            if (item != null)
            {
                item.AddAddedValue(value);
            }
            else
            {
                SetNewNature(key, 0, value, 0);
            }
        }

        public void SetNatureAddedValue(NatureType key, Int64 value)
        {
            NatureItem item = GetNature(key);
            if (item != null)
            {
                item.SetAddedValue(value);
            }
            else
            {
                SetNewNature(key, 0, value, 0);
            }
        }

        public Int64 GetNatureAddedValue(NatureType key)
        {
            Int64 value = 0;
            NatureItem item = GetNature(key);
            if (item != null)
            {
                value = item.AddedValue;
            }
            return value;
        }

    }
}