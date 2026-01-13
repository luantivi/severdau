using Logger;
using Microsoft.CSharp;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using UtilityLibrary;

namespace ProtocolObjectParserLib
{
    public class ParseCode
    {

        /// <summary>
        /// 根据反射读取协议dll,并生成协议解析源码
        /// </summary>
        /// <param name="assemblyName"></param>
        public static string AssemblyParseDll(string assemblyName)
        {
            AssemblyHandler handler = new AssemblyHandler();
            AssemblyResult result = handler.GetClassName(assemblyName);
            result.AssemblyNameList = new List<string>();
            result.AssemblyNameList.Add(assemblyName);

            string strGenerateCode = GenerateCodeModel.GenerateCode(result.ClassList);
            //string codeFileName = "Client_Code.cs";
            string codeFileName = ConstData.GenrateCodeFileName;

            try
            {
                string desDirectory = PathExt.codePath + ConstData.GenrateCodePathName;

                if (!Directory.Exists(desDirectory))
                {
                    Directory.CreateDirectory(desDirectory);
                }

                string codeFileFullName = desDirectory + codeFileName;

                FileInfo fCodeFileName = new FileInfo(codeFileFullName);
                //StreamWriter wResponseRecv = _file.CreateText();
                //wResponseRecv.WriteLine(strGenerateCode);
                //    ////wResponseRecv.Close();
                FileStream _file = new FileStream(codeFileFullName, FileMode.Create, FileAccess.Write, FileShare.Read);
                if (_file.CanWrite)
                {
                    StreamWriter wResponseRecv = new StreamWriter(_file);
                    wResponseRecv.WriteLine(strGenerateCode);
                    wResponseRecv.Close();
                    _file.Close();
                }
                else
                {
                    Log.Debug($"write {codeFileFullName} fail!");
                }

                //    //string desDirectory1 = PathExt.toolsPath +ConstData.ProtocolMethodsMakerPath+ ConstData.GenrateCodePathName;

                //    //if (!Directory.Exists(desDirectory1))
                //    //{
                //    //    Directory.CreateDirectory(desDirectory1);
                //    //}

                //    //string codeFileFullName1 = desDirectory1 + codeFileName;
                //    ////FileInfo fCodeFileName1 = new FileInfo(codeFileFullName1);
                //    ////StreamWriter wResponseRecv1 = fCodeFileName1.CreateText();
                //    ////wResponseRecv1.WriteLine(strGenerateCode);
                //    ////wResponseRecv1.Close();

                //    //FileStream _file1 = new FileStream(codeFileFullName1, FileMode.Create, FileAccess.Write, FileShare.Read);
                //    //if (_file1.CanWrite)
                //    //{
                //    //    StreamWriter wResponseRecv = new StreamWriter(_file1);
                //    //    wResponseRecv.WriteLine(strGenerateCode);
                //    //    wResponseRecv.Close();
                //    //    _file1.Close();
                //    //}
                //    //else
                //    //{
                //    //    Log.Debug($"write {codeFileFullName} fail!");
                //    //}

            }
            catch (System.Exception e)
            {
                Log.Error("e {0}",e.Message);
            }

            return strGenerateCode;
        }

        /// <summary>
        /// 动态编译并执行代码
        /// </summary>
        /// <param name="filesNames">代码</param>
        /// <param name="newPath">输出dll路径</param>
        /// <returns>返回输出内容</returns>
        public static CompilerResults DebugRunSource(string[] sources, string newPath)
        {
            CompilerParameters paras = new CompilerParameters();

            paras.ReferencedAssemblies.Add(@"System.dll");
            paras.ReferencedAssemblies.Add(@"System.IO.dll");
            paras.ReferencedAssemblies.Add(@"System.Xml.dll");
            //paras.ReferencedAssemblies.Add(@"protobuf-net.dll");
            paras.ReferencedAssemblies.Add(@"Google.Protobuf.dll");
            paras.ReferencedAssemblies.Add(ConstData.ServerMsgDll);
            paras.ReferencedAssemblies.Add(@"ProtocolObjectParserLib.dll");
            paras.ReferencedAssemblies.Add(@"MessagePacker.dll");

            paras.OutputAssembly = newPath;

            CSharpCodeProvider complier = new CSharpCodeProvider();
            CompilerResults result = complier.CompileAssemblyFromSource(paras, sources);
            return result;
        }


        ///// <summary>
        ///// 动态编译并执行代码
        ///// </summary>
        ///// <param name="filesNames">代码</param>
        ///// <param name="newPath">输出dll路径</param>
        ///// <returns>返回输出内容</returns>
        //public static CompilerResults DebugRun(string [] filesNames, string newPath)
        //{

        //    CompilerParameters paras = new CompilerParameters();

        //    paras.ReferencedAssemblies.Add(@"System.dll");
        //    paras.ReferencedAssemblies.Add(@"System.IO.dll");
        //    paras.ReferencedAssemblies.Add(@"System.Xml.dll");
        //    //paras.ReferencedAssemblies.Add(@"protobuf-net.dll");
        //    paras.ReferencedAssemblies.Add(@"Google.Protobuf.dll");
        //    paras.ReferencedAssemblies.Add(ConstData.ServerMsgDll);
        //    paras.ReferencedAssemblies.Add(@"ProtocolObjectParserLib.dll");
        //    paras.ReferencedAssemblies.Add(@"MessagePacker.dll");

        //    paras.GenerateInMemory = true;
        //    paras.GenerateExecutable = false;
        //    paras.OutputAssembly = newPath;

        //    List<string> sources = new List<string>();
        //    foreach (var item in filesNames)
        //    {
        //        FileStream _file = new FileStream(item, FileMode.Open, FileAccess.Read, FileShare.Read);
        //        if (_file.CanRead)
        //        {
        //            StreamReader wResponseRecv = new StreamReader(_file);
        //            string source = wResponseRecv.ReadToEnd();
        //            wResponseRecv.Close();
        //            sources.Add(source);
        //        }
        //        else
        //        {
        //            Log.Debug($"write {item} fail!");
        //        }
        //        _file.Close();
        //    }

        //    CSharpCodeProvider complier = new CSharpCodeProvider();
        //    CompilerResults result = complier.CompileAssemblyFromSource(paras, sources.ToArray());
        //    return result;
        //}
    }
}
