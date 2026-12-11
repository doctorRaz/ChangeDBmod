using drz.MulticadInterop;
using Multicad.Runtime;
using System.ComponentModel;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>

    public class TestCommand
    {
        [Description("Отправка уведомления в Multicad")]
        [CommandMethod("drz_changedb_testMC", CommandFlags.NoCheck | CommandFlags.NoPrefix)]
        public static void drz_notifay()
        {
            MulticadNotificator.WriteMessage("Hello Multicad");
        }
    }
}