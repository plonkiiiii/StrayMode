// Cheat codes: for when you want STRAYMODE but also want to live.
using GameConsole;

namespace Straymode
{ 
    // Debug log cheat. For when you want to read the Matrix.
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
        // Execute order 66. (Just a cheat command, don't worry.)
        public void Execute(GameConsole.Console con, string[] args)
        {
            MainCode.Debugging = !MainCode.Debugging;
            MainCode.Log("Debugging " + (MainCode.Debugging?"Enabled":"Disabled"), default, true);
        }
    }

    // Refresh Cat. Not a cat. Sadly. It refreshes the catalog. Still a good kitty.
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
        // Just do it.
        public void Execute(GameConsole.Console con, string[] args)
        {
            MainCode.RefreshCatalogExperimental();
            MainCode.Log("Trying to refresh catalogs...", 2, true);
        }
    }
}
