using System;
using System.Linq;
using System.Windows.Forms;

namespace DORT_ISLEM_OGREN
{
    internal static class Program
    {
        public static GameState State;

        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            State = Storage.LoadState();

            // Command line cheat: "oyun.exe open x"
            if (args != null && args.Length >= 2 && args[0].ToLower() == "open")
            {
                if (args[1].ToLower() == "all")
                {
                    for (int i = 1; i <= GameState.MaxLevel; i++)
                        State.UnlockLevel(i);
                }
                else
                {
                    if (int.TryParse(args[1], out int lvl))
                    {
                        if (lvl >= 2 && lvl <= GameState.MaxLevel) State.UnlockLevel(lvl);
                    }
                }
                Storage.SaveState(State);
            }

            Application.Run(new Form1());
        }
    }
}
