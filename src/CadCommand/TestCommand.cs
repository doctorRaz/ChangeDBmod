using drz.MulticadInterop;
using dRz.docProps.Infrastructure;
using System.ComponentModel;
using System.Reflection;

#if AC

using App = Autodesk.AutoCAD.ApplicationServices;
using Ed = Autodesk.AutoCAD.EditorInput;
using Rtm = Autodesk.AutoCAD.Runtime;

#elif NC

using App = HostMgd.ApplicationServices;
using Ed = HostMgd.EditorInput;
using Rtm = Teigha.Runtime;

#endif

//[assembly: Rtm.CommandClass(typeof(drz.ChangeDBmod.ChangeDBmod))]

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Содержит вспомогательные команды, используемые при отладке.
    /// </summary>
    public class TestCommand
    {
        /// <summary>
        /// Отправляет тестовое сообщение через механизм уведомлений Multicad.
        /// </summary>

#if DEBUG

        [Rtm.CommandMethod("drz_changedb_test", Rtm.CommandFlags.Session)]
        [Description("Отправка уведомления в Multicad")]
        public static void drz_notifay()
        {
            MulticadNotificator.WriteMessage("Hello Multicad");
        }

#endif
    }
}