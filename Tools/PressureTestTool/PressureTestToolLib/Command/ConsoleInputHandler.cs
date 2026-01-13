using System;
using UtilityLibrary;

namespace PressureTestToolLib
{

    public class ConsoleInputHandler : Singleton<ConsoleInputHandler>
    {
        bool run = true;

        CommandChain commandChain =new CommandChain();
        public void Init()
        {
            commandChain.AddCommand(new Command_AddClient());
            commandChain.AddCommand(new Command_ChoseOneClient());
            commandChain.AddCommand(new Command_GetCount());
            commandChain.AddCommand(new Command_Exit());

            commandChain.AddCommand(new Command_Login());
            commandChain.AddCommand(new Command_Move());
            commandChain.AddCommand(new Command_Dungeon());
            commandChain.AddCommand(new Command_State());
            commandChain.AddCommand(new Command_ChangeMap());
            commandChain.AddCommand(new Command_Arena());
            commandChain.AddCommand(new Command_HeroLevelUp());
            commandChain.AddCommand(new Command_HeroAwaken());
            commandChain.AddCommand(new Command_HeroOperateCRUD());
            commandChain.AddCommand(new Command_CompleteTask());
            commandChain.AddCommand(new Command_Chat());
            commandChain.AddCommand(new Command_LoginCount());
            commandChain.AddCommand(new Command_Recharge());
            commandChain.AddCommand(new Command_DoTaskContiously());
            commandChain.AddCommand(new Command_DrawHero());
            commandChain.AddCommand(new Command_SearchFriend());
            commandChain.AddCommand(new Command_AddFriend());
        }

        public void Run()
        {
            while (run)
            {
                try
                {
                    string cmd = Console.ReadLine().ToLower().Trim();
                    Read(cmd);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }
        }

        public void Read(string cmd)
        {
            Parameter parameter = new Parameter();
            parameter.Format(cmd);
            commandChain.Excute(parameter);
        }

        public void ReadUntilEnterWorld(string cmd)
        {
            Parameter parameter = new Parameter();
            parameter.Format(cmd);
            while (true)
            {

            }
            commandChain.Excute(parameter);
        }
    }
}
