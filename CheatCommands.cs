using GameConsole;

namespace Straymode
{ 
    public class DebugLog : ICommand
    {
        public string Name
        {
            get
            {
                return "straymode-devmode";
            }
        }
        public string Description
        {
            get
            {
                return "";
            }
        }
        public string Command
        {
            get
            {
                return "straymode-devmode";
            }
        }
        public void Execute(GameConsole.Console con, string[] args)
        {
            MainCode.Debugging = !MainCode.Debugging;
            MainCode.Log("Debugging " + (MainCode.Debugging?"Enabled":"Disabled"), default, true);
        }
    }

    public class RefreshCat : ICommand
    {
        public string Name
        {
            get
            {
                return "straymode-refresh";
            }
        }
        public string Description
        {
            get
            {
                return "";
            }
        }
        public string Command
        {
            get
            {
                return "straymode-refresh";
            }
        }
        public void Execute(GameConsole.Console con, string[] args)
        {
            MainCode.RefreshCatalogExperimental();
            MainCode.Log("Trying to refresh catalogs...", 2, true);
        }
    }
}
