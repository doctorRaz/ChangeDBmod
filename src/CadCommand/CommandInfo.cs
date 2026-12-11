using dRz.docProps.Infrastructure;
using System.ComponentModel;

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
    /// Содержит команду вывода сведений о приложении и доступных командах.
    /// </summary>
    public class CommandInfo
    {
        /// <summary>
        /// Выводит сведения о приложении, CAD-хосте и зарегистрированных командах.
        /// </summary>
        [Rtm.CommandMethod("drz_changedb_Info", Rtm.CommandFlags.Session)]
        [Description("Информация о программе, хосте и командах changedb")]
        public static void ListInfo()
        {
            string msg = AllInfo.Info();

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