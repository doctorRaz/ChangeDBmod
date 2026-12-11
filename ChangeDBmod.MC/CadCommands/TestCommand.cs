using drz.MulticadInterop;
using Multicad.Runtime;
using System.ComponentModel;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Содержит вспомогательные команды для проверки взаимодействия с Multicad.
    /// </summary>

    public class TestCommand
    {
        /// <summary>
        /// Отправляет тестовое сообщение через механизм уведомлений Multicad.
        /// </summary>
        [Description("Отправка уведомления в Multicad")]
        [CommandMethod("drz_changedb_testMC", CommandFlags.NoCheck | CommandFlags.NoPrefix)]
        public static void drz_notifay()
        {
            MulticadNotificator.WriteMessage("Hello Multicad");
        }
    }
}