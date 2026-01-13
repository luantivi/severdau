using System.Collections.Generic;
using System.Linq;

namespace CommonUtility
{
    /// <summary>
    /// 按照添加删除顺序排序的map
    /// </summary>
    public class ARSortMap<K, V>
    {
        private readonly List<K> keys = new List<K>();
        private readonly Dictionary<K, V> map = new Dictionary<K, V>();

        public int Count { get { return map.Count; } }

        public List<V> Values {get{ return map.Values.ToList(); }}

        public void Add(K key, V value)
        {
            map.Add(key, value);//有重复key直接在此抛出异常
            keys.Add(key);
        }

        public bool TryGetValue(K key, out V value)
        {
            if (map.TryGetValue(key, out value))
            {
                return true;
            }

            return false;
        }

        public bool ContainsKey(K key)
        {
            return map.ContainsKey(key);
        }

        public V this[K key]
        {
            get { return map[key]; } 
        }

        public bool Remove(K key)
        {
            if (!map.ContainsKey(key))
            {
                return false;
            }

            keys.Remove(key);
            map.Remove(key);
            return true;
        }

        public IEnumerator<KeyValuePair<K,V>> GetEnumerator()
        {
            foreach (var key in keys)
            {
                yield return new KeyValuePair<K, V>(key, map[key]);
            }
        }
    }
}
