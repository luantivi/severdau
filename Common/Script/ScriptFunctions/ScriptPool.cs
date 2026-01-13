using Logger;
using Microsoft.CSharp;
using ScriptInterfaces;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

/**
 * 
 * @author 失足程序员
 * @Blog http://www.cnblogs.com/ty408/
 * @mail 492794628@qNum.com
 * @phone 13882122019
 * 
 */
namespace ScriptFunctions
{
    /// <summary>
    /// 加载脚本文件
    /// <para>PS:</para>
    /// <para>@author 失足程序员</para>
    /// <para>@Blog http://www.cnblogs.com/ty408/</para>
    /// <para>@mail 492794628@qNum.com</para>
    /// <para>@phone 13882122019</para>
    /// </summary>
    public class ScriptPool
    {
        //private static Logger log = SzLogger.getLogger();

        //TestMain.TestString = "我是第二次";
        //LoadScriptManager.Instance.LoadCSharpFile(new string[] { @"F:\javatest\ConsoleApplication6\CodeDomeCode" }, new List<String>() { ".cs" });
        //Console.ReadLine();
        //{
        //    var rets = LoadScriptManager.Instance.Instances<ITestScript>();
        //    foreach (var item in rets)
        //    {
        //        item.TestShowString("加载");
        //    }
        //}

        HashSet<String> ddlNames = new HashSet<String>();

        //                        接口名称                 类全称命名空间
        private Dictionary<String, Dictionary<String, IBaseScript>> ScriptInstances = new Dictionary<String, Dictionary<String, IBaseScript>>();

        public ScriptPool() { }

        #region 返回查找的脚本实例 public IEnumerable<T> Instances<T>()
        /// <summary>
        /// 返回查找的脚本实例
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <returns></returns>
        public IEnumerable<T> GetScripts<T>()
        {
            //使用枚举迭代器，避免了再一次创建对象
            string typeName = typeof(T).Name;
            if (ScriptInstances.ContainsKey(typeName))
            {
                var items = ScriptInstances[typeName];
                foreach (var item in items)
                {
                    if (item.Value is T)
                    {
                        yield return (T)item.Value;
                    }
                }
            }
        }
        #endregion

        #region 根据指定的文件动态获取程序集
        public void LoadCSharpDll(string[] paths, params string[] dllName)
        {
            Dictionary<String, Dictionary<String, IBaseScript>> tempInstances = new Dictionary<String, Dictionary<String, IBaseScript>>();

            if (paths != null)
            {
                List<String> fileNames = new List<String>();
                ActionPath(paths, new List<string>() { ".dll" }, ref fileNames);
                foreach (var pathName in fileNames)
                {
                    LoadCSharpLibraryFile(pathName, tempInstances);
                }
            }

             if (dllName != null)
            {
                foreach (var pathName in dllName)
                {
                    LoadCSharpLibraryFile(pathName, tempInstances);
                }
            }

            lock (ScriptInstances)
            {
                ScriptInstances = tempInstances;
            }
        }

        private void LoadCSharpLibraryFile(string pathName, Dictionary<String, Dictionary<String, IBaseScript>> tempInstances)
        {
            byte[] bFile = null;
            using (FileStream fs = new FileStream(pathName, FileMode.Open, FileAccess.Read))
            {
                using (BinaryReader br = new BinaryReader(fs))
                {
                    bFile = br.ReadBytes((int)fs.Length);
                    if (pathName.EndsWith(".dll"))
                    {
                        string pathName2 = pathName.Substring(0, pathName.LastIndexOf(".")) + ".pdb";
                        if (File.Exists(pathName2))
                        {
                            byte[] bFile2 = null;
                            using (FileStream fs2 = new FileStream(pathName2, FileMode.Open, FileAccess.Read))
                            {
                                using (BinaryReader br2 = new BinaryReader(fs2))
                                {
                                    bFile2 = br2.ReadBytes((int)fs2.Length);

                                    Assembly assembly = Assembly.Load(bFile, bFile2);
                                    ActionAssembly(assembly, tempInstances);
                                }
                            }
                        }
                        else
                        {
                            Assembly assembly = Assembly.Load(bFile);
                            ActionAssembly(assembly, tempInstances);
                        }
                        
                    }
                    else
                    {
                        Assembly assembly = Assembly.Load(bFile);
                        ActionAssembly(assembly, tempInstances);
                    }
                }
            }
        }
        #endregion

        #region 根据指定的文件动态编译获取实例 public void LoadCSharpFile(string[] paths, List<String> extensionNames, params string[] dllName)
        /// <summary>
        /// 根据指定的文件动态编译获取实例
        /// <para>如果需要加入调试信息，加入代码 System.Diagnostics.Debugger.Break();</para>
        /// <para>如果传入的是目录。默认只会加载目录中后缀“.cs”文件</para>
        /// </summary>
        /// <param name="paths">
        /// 可以是目录也可以是文件路径
        /// </param>
        /// <param name="dllName">加载的附加DLL文件的路径，绝对路径</param>
        public List<String> LoadCSharpFile(string[] paths, params string[] dllName)
        {
            return LoadCSharpFile(paths, null, dllName);
        }

        List<String> csExtensionNames = new List<String>() { ".cs" };
        string exts = ".dll,.exe,";

        /// <summary>
        /// 根据指定的文件动态编译获取实例
        /// <para>如果需要加入调试信息，加入代码 System.Diagnostics.Debugger.Break();</para>
        /// <para>如果传入的是目录。默认只会加载目录中后缀“.cs”文件</para>
        /// </summary>
        /// <param name="paths">
        /// 可以是目录也可以是文件路径
        /// </param>
        /// <param name="extensionNames">需要加载目录中的文件后缀</param>
        /// <param name="dllName">加载的附加DLL文件的路径，绝对路径</param>
        public List<String> LoadCSharpFile(String[] paths, List<String> extensionNames, params String[] dllName)
        {
            List<String> retStrs = new List<String>();
            if (extensionNames == null)
            {
                extensionNames = csExtensionNames;
            }


            var asss = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var item in asss)
            {
                try
                {
                    if (!item.ManifestModule.IsResource() && !"<未知>".Equals(item.ManifestModule.FullyQualifiedName))
                    {
                        String ext = System.IO.Path.GetExtension(item.ManifestModule.FullyQualifiedName).ToLower();
                        if (exts.Contains(ext))
                        {
                            ddlNames.Add(item.ManifestModule.FullyQualifiedName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("查找需要的dll路径错误1：" + item.ManifestModule.FullyQualifiedName, ex);
                }
            }

            foreach (var item in dllName)
            {
                try
                {
                    String ext = System.IO.Path.GetExtension(item).ToLower();
                    if (exts.Contains(ext))
                    {
                        ddlNames.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("查找需要的dll路径错误2：" + item, ex);
                }
            }
            //foreach (var item in ddlNames)
            //{
            //    try
            //    {
            //        Log.Write("加载依赖程序集：" + System.IO.Path.GetFileName(item));
            //    }
            //    catch (Exception)
            //    {
            //        Log.Error("加载依赖程序集：" + item);
            //    }
            //}
            List<String> fileNames = new List<String>();
            ActionPath(paths, extensionNames, ref fileNames);
            if (fileNames.Count == 0)
            {
                retStrs.Add("目录不存在任何脚本文件");
                return retStrs;
            }

            CSharpCodeProvider provider = new CSharpCodeProvider();
            CompilerParameters parameter = new CompilerParameters();
            //不输出编译文件
            parameter.GenerateExecutable = false;
            //生成调试信息
            parameter.IncludeDebugInformation = true;
            //需要调试必须输出到内存
            parameter.GenerateInMemory = true;
            //添加需要的程序集
            parameter.ReferencedAssemblies.AddRange(ddlNames.ToArray());
            //System.Environment.CurrentDirectory            
            CompilerResults result = provider.CompileAssemblyFromFile(parameter, fileNames.ToArray());//根据制定的文件加载脚本
            if (result.Errors.HasErrors)
            {
                var item = result.Errors.GetEnumerator();
                while (item.MoveNext())
                {
                    Log.Error("动态加载文件出错了！" + item.Current.ToString());
                }
            }
            else
            {
                Dictionary<string, Dictionary<string, IBaseScript>> tempInstances = new Dictionary<string, Dictionary<string, IBaseScript>>();
                ActionAssembly(result.CompiledAssembly, tempInstances);
                if (retStrs.Count == 0 && tempInstances.Count > 0)
                {
                    this.ScriptInstances = tempInstances;
                }
            }
            return retStrs;
        }
        #endregion

        #region 根据指定的文件动态编译获取实例 public void LoadDll(string[] paths)

        List<String> dllExtensionNames = new List<String>() { ".dll", ".DLL" };

        /// <summary>
        /// 根据指定的文件动态编译获取实例
        /// <para>如果需要加入调试信息，加入代码 System.Diagnostics.Debugger.Break();</para>
        /// </summary>
        /// <param name="paths">
        /// 可以是目录也可以是文件路径
        /// <para>如果传入的是目录。只会加载目录中后缀“.dll”,“.DLL”文件</para>
        /// </param>
        public List<String> LoadDllFromBinary(params string[] paths)
        {
            List<String> retStrs = new List<String>();
            List<String> fileNames = new List<String>();
            ActionPath(paths, dllExtensionNames, ref fileNames);
            if (fileNames.Count == 0) { retStrs.Add("目录不存在任何脚本文件"); return retStrs; }
            try
            {
                List<byte> bFile = new List<byte>();
                Dictionary<string, Dictionary<string, IBaseScript>> tempInstances = new Dictionary<string, Dictionary<string, IBaseScript>>();
                foreach (var path in fileNames)
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        using (BinaryReader br = new BinaryReader(fs))
                        {
                            bFile.AddRange(br.ReadBytes((int)fs.Length));
                        }
                    }
                }
                ActionAssembly(Assembly.Load(bFile.ToArray()), tempInstances);
                if (retStrs.Count == 0 && tempInstances.Count > 0)
                {
                    this.ScriptInstances = tempInstances;
                }
            }
            catch (Exception ex)
            {
                Log.Error("动态加载文件", ex);
            }
            return retStrs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paths"></param>
        public List<String> LoadDllFromFile(params string[] paths)
        {
            List<String> retStrs = new List<String>();
            List<String> fileNames = new List<String>();
            ActionPath(paths, dllExtensionNames, ref fileNames);
            if (fileNames.Count == 0) { retStrs.Add("目录不存在任何脚本文件"); return retStrs; }
            Dictionary<string, Dictionary<string, IBaseScript>> tempInstances = new Dictionary<string, Dictionary<string, IBaseScript>>();
            foreach (var path in fileNames)
            {
                try
                {
                    ActionAssembly(Assembly.LoadFrom(path), tempInstances);
                }
                catch (Exception ex)
                {
                    Log.Error("动态加载文件", ex);
                }
            }

            if (retStrs.Count == 0 && tempInstances.Count > 0)
            {
                this.ScriptInstances = tempInstances;
            }
            return retStrs;
        }
        #endregion

        #region 处理加载出来的实例 void ActionAssembly(Assembly assembly)
        string baseScriptName = typeof(IBaseScript).Name;
        /// <summary>
        /// 处理加载出来的实例
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="tempInstances"></param>
        /// <param name="retStrs"></param>
        void ActionAssembly(Assembly assembly, Dictionary<string, Dictionary<string, IBaseScript>> tempInstances)
        {
            //获取加载的所有对象模型
            Type[] instances = assembly.GetExportedTypes();
            foreach (var itemType in instances)
            {
                if (!itemType.IsClass || itemType.IsAbstract)
                {
                    continue;
                }
                try
                {
                    //获取单个模型的所有继承关系和接口关系
                    Type[] interfaces = itemType.GetInterfaces();
                    if (interfaces == null || interfaces.Length == 0)
                    {
                        Log.Warn("动态加载 " + itemType.FullName + " 没有实现IBaseScript接口");
                        continue;
                    }

                    //生成实例
                    object obj = assembly.CreateInstance(itemType.FullName);
                    //if (obj is IInitBaseScript)
                    //{
                    //    (obj as IInitBaseScript).InitScript();
                    //}

                    if (obj is IBaseScript)
                    {
                        foreach (var iteminterface in interfaces)
                        {
                            if (iteminterface.Name == baseScriptName)
                            {
                                continue;
                            }
                            //Log.Write("动态加载实例：" + itemType.FullName + " : " + iteminterface.FullName);
                            //加入对象集合
                            if (!tempInstances.ContainsKey(iteminterface.Name))
                            {
                                tempInstances[iteminterface.Name] = new Dictionary<string, IBaseScript>();
                            }
                            //基于对象的命名空间区分不同的文件；
                            tempInstances[iteminterface.Name][itemType.FullName] = (IBaseScript)obj;
                        }
                    }
                    else
                    {
                        Log.Warn("动态加载 " + itemType.FullName + " 没有实现IBaseScript接口");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("动态加载Error：" + ex.Message);
                    //retStrs.Add("动态加载Error：" + ex.Message);
                }
            }
        }
        #endregion

        #region 处理传入的路径 void ActionPath(string[] paths, List<String> extensionNames, ref List<String> fileNames)
        /// <summary>
        /// 处理传入的路径，
        /// </summary>
        /// <param name="paths"></param>
        /// <param name="extensionNames"></param>
        /// <param name="fileNames"></param>
        void ActionPath(string[] paths, List<String> extensionNames, ref List<String> fileNames)
        {
            foreach (var tempPath in paths)
            {
                string path = Path.GetFullPath(tempPath);
                //Log.Write(path);
                if (System.IO.Path.HasExtension(path))
                {
                    if (System.IO.File.Exists(path))
                    {
                        fileNames.Add(path);
                        //编译文件
                        //Log.Write("动态加载文件：" + path);
                    }
                    else
                    {
                        Log.Warn("动态加载文件 无法找到文件：" + path);
                    }
                }
                else
                {
                    GetFiles(path, extensionNames, ref fileNames);
                }
            }
        }
        #endregion

        #region 根据指定文件夹获取指定路径里面全部文件 void GetFiles(string sourceDirectory, List<String> extensionNames, ref  List<String> fileNames)
        /// <summary>
        /// 根据指定文件夹获取指定路径里面全部文件
        /// </summary>
        /// <param name="sourceDirectory">目录</param>
        /// <param name="extensionNames">需要获取的文件扩展名</param>
        /// <param name="fileNames">返回文件名</param>
        void GetFiles(string sourceDirectory, List<String> extensionNames, ref  List<String> fileNames)
        {
            if (!Directory.Exists(sourceDirectory))
            {
                Log.Error("动态加载文件", new Exception("目录 " + sourceDirectory + " 未能找到需要加载的脚本文件"));
                return;
            }
            {
                //获取所有文件名称
                string[] fileName = Directory.GetFiles(sourceDirectory);
                foreach (string path in fileName)
                {
                    if (System.IO.File.Exists(path))
                    {
                        string extName = System.IO.Path.GetExtension(path);
                        if (extensionNames.Contains(extName))
                        {
                            fileNames.Add(path);
                            //编译文件
                            //Log.Write("动态加载文件：" + path);
                        }
                    }
                    else
                    {
                        Log.Warn("动态加载 无法找到文件：" + path);
                    }
                }
            }
            //获取所有子目录名称
            string[] directionName = Directory.GetDirectories(sourceDirectory);
            foreach (string directionPath in directionName)
            {
                //递归下去
                GetFiles(directionPath, extensionNames, ref fileNames);
            }
        }
        #endregion
    }
}
