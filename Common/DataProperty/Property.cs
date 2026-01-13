using System;

namespace DataProperty
{
    /// <summary>
    /// 类型
    /// </summary>
    public enum ValueType
    {
        /// <summary>
        /// INT
        /// </summary>
        INT,
        /// <summary>
        ///
        ///LONG
        /// 
        LONG,
        /// FLOAT
        /// </summary>
        FLOAT,
        /// <summary>
        /// STRING
        /// </summary>
        STRING
    }
    /// <summary>
    /// 属性
    /// </summary>
    public class Property : ICloneable
    {
        private string strValue;

        private ValueType type;
        private string key;
        private object value;
        /// <summary>
        /// 类型
        /// </summary>
        public ValueType Type { get { return type; } set { type = value; } }
        /// <summary>
        /// KEY
        /// </summary>
        public string Key { get { return key; } set { key = value; } }
        /// <summary>
        /// 值
        /// </summary>
        public object Value { get { return value; } }
        /// <summary>
        /// 构造函数
        /// </summary>
        public Property(ValueType type, string key, object value)
        {
            Set(type, key, value);
        }

        public Property()
        {

        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            var clone = new Property();
            clone.type = type;
            clone.key = key;
            clone.value = value;
            clone.strValue = strValue;
            return clone;
        }
        /// <summary>
        /// 解析
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void ParseSet(string key, string srcString)
        {
            this.key = key;
            this.strValue = srcString;
            this.type = ParseValue(srcString,out value);
        }

        public static ValueType ParseValue(string input, out object outValue)
        {
            ValueType ret;

            int outInt;
            float outFloat;
            long outLong;

            if (int.TryParse(input, out outInt))
            {
                ret = ValueType.INT;
                outValue = outInt;
            }
            else if (long.TryParse(input, out outLong))
            {
                ret = ValueType.LONG;
                outValue = outLong;
            }
            else if (float.TryParse(input, out outFloat))
            {
                ret = ValueType.FLOAT;
                outValue = outFloat;
            }
            else
            {
                ret = ValueType.STRING;
                outValue = input;
            }

            return ret;
        }

        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(string key, int value)
        {
            Set(ValueType.INT, key, value);
        }
        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(string key, float value)
        {
            Set(ValueType.FLOAT, key, value);
        }
        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(string key, string value)
        {
            Set(ValueType.STRING, key, value);
        }
        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(ValueType type, string key, object value)
        {
            this.type = type;
            this.key = key;
            this.value = value;
            this.strValue = value.ToString().Trim();
        }
        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        public void Set(ValueType type, object value)
        {
            this.type = type;
            this.value = value;
            this.strValue = value.ToString().Trim();
        }

        /// <summary>
        /// 取STRING
        /// </summary>
        /// <returns></returns>
        public string GetString()
        {
            //return value.ToString().Trim();
            return strValue;
        }

        /// <summary>
        /// 取INT值
        /// </summary>
        /// <returns></returns>
        public int GetInt()
        {
            if (type == ValueType.STRING)
            {
                int ret = 0;
                int.TryParse(value.ToString().Trim(), out ret);
                return ret;
            }
            else if (type == ValueType.FLOAT)
            {
                return (int)(float)value;
            }
            
            return (int)value;
        }
        
        /// <summary>
        /// 取LONG值
        /// </summary>
        /// <returns></returns>
        public long GetLong()
        {
            if (type == ValueType.STRING)
            {
                long ret = 0;
                long.TryParse(value.ToString().Trim(), out ret);
                return ret;
            }
            else if (type == ValueType.INT)
            {
                return (int)value;
            }
            else if (type == ValueType.LONG)
            {
                return (long)value;
            }
            else if (type == ValueType.FLOAT)
            {
                return (long)(float)value;
            }
            
            return (long)value;
        }

        /// <summary>
        /// 取FLOAT
        /// </summary>
        /// <returns></returns>
        public float GetFloat()
        {
            if (type == ValueType.STRING)
            {
                float ret = 0.0f;
                float.TryParse(value.ToString().Trim(), out ret);
                return ret;
            }
            else if (type == ValueType.INT)
            {
                return (float)(int)value;
            }
            return (float)value;
        }
    }
}
