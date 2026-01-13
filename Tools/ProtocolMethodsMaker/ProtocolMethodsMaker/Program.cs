using ProtocolObjectParserLib;
using System;
using UtilityLibrary;

namespace ProtocolMethodsMaker
{
    class Program
    {
        static void Main(string[] args)
        {
            LogManager.inst.Init();
            PathExt.InitPath();
            try
            {
                AssemblyParser.AssemblyParse(PathExt.codePath);
                Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.StackTrace}");
                Console.ReadKey();
                throw;
            }
      
        }
       
    }
}
