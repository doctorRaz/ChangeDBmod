using drz.MulticadInterop;
using dRz.docProps.Infrastructure;
using Multicad.DatabaseServices;
using Multicad.Runtime;
using System.ComponentModel;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>

    public class CommandInfo
    {
        /// <summary>
        /// Переключает базу данных Multicad.
        /// </summary>
        [Description("Информация о программе, хосте и командах changedb")]
        [CommandMethod("drz_changedb_InfoMC", CommandFlags.NoCheck | CommandFlags.NoPrefix)]
        public static void ListInfo()
        {
            string msg = AllInfo.Info();

            MulticadNotificator.WriteMessage(msg);
        }
    }
}