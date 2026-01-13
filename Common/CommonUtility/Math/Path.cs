using System.IO;
namespace CommonUtility
{
    public class PathExt
    {
        static private string basePath = string.Empty;
        static private string dataPath = string.Empty;
        static private string clientDataPath = string.Empty;
        static private string sharedDataPath = string.Empty;
        //static private string serverDataPath = string.Empty;
        static private string toolPath = string.Empty;
        static private string serverPath = string.Empty;

        static public void SetPath(string inputPath)
        {
            basePath = inputPath;
            dataPath = PathCombine(inputPath, "Data");
            sharedDataPath = PathCombine(dataPath, "Shared");
            clientDataPath = PathCombine(inputPath, "Client");
            toolPath = PathCombine(inputPath, "Tool");
            serverPath = PathCombine(inputPath, "Server");
            //serverDataPath = dataPath;
        }

        private static string PathCombine(string inputPath, string folder)
        {
            string newPath = Path.Combine(inputPath, folder);
            if (!Directory.Exists(newPath))
            {
                Directory.CreateDirectory(newPath);
            }
            return newPath;
        }

        static public string FullPathFromRoot(string subDir)
        {
            return PathCombine(basePath, subDir);
        }
        static public string FullPathFromClientData(string subDir)
        {
            return PathCombine(clientDataPath, subDir);
        }
        static public string FullPathFromSharedData(string subDir)
        {
            return PathCombine(sharedDataPath, subDir);
        }
        static public string FullPathFromServerData(string subDir)
        {
            return PathCombine(dataPath, subDir);
        }
        static public string FullPathFromTool(string subDir)
        {
            return PathCombine(toolPath, subDir);
        }
        static public string FullPathFromServer(string subDir)
        {
            return PathCombine(serverPath, subDir);
        }
    }
}
