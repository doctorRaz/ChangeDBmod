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
    /// Команды ChangeDBmod.
    /// </summary>
    public class CommandInfo
    {

#if !MC
        [CommandMethod("drz_changedb_Info", Rtm.CommandFlags.Session)]
        [Description("Информация о программе, хосте и командах changedb")]

#endif
        public static void ListInfo()
        {
            CadInfo сadInfo = new();

            AddOnInfo addOnInfo = new(Assembly.GetExecutingAssembly());

            string msg = $"Hello {addOnInfo.ToString()} for {сadInfo.ToString()}\n";

            msg += "drz_changedb\tПереключение базы данных Multicad\n";
            msg += "drz_changedb_Info\tИнформация о программе, хосте и командах changedb\n";

#if DEBUG

            msg += "drz_notifay\tОтправка уведомления в Multicad (только в режиме отладки)\n";
#endif
            msg += "------------------------------------------";

            App.Document doc = App.Application.DocumentManager.MdiActiveDocument;

            if (doc == null)
            {
                App.Application.ShowAlertDialog(msg);

                return;
            }

            Ed.Editor ed = doc.Editor;

            ed.WriteMessage(msg);
        }
    }
}