using Logger;
using System;
using System.IO;
using UtilityLibrary;

namespace PressureTestToolLib
{
    public class CryptoManage : Singleton<CryptoManage>
    {
        static string key;
        public static string Key
        {
            get { return key; }
            private set { key = value; }
        }

        public void Init()
        {
            try
            {
                string path = PathExt.dataPath + @"\PublicKey.key";
                FileStream fsRead = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fsRead);
                key = sr.ReadLine();

                sr.Close();
                fsRead.Close();
                Log.Info("PublicKey set success");
            }
            catch (Exception e)
            {
                Log.Error("PublicKey set fail:{0}", e.ToString());
            }
        }
    }
}
