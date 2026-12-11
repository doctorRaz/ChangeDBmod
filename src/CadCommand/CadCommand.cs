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

//[assembly: Rtm.CommandClass(typeof(drz.ChangeDBmod.CadCommand))]

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>
    public class CadCommand
    {
        /// <summary>
        /// Переключает базу данных Multicad.
        /// </summary>
        [Rtm.CommandMethod("drz_changedb", Rtm.CommandFlags.Session)]
        [Description("Переключение базы данных Multicad")]
        public static void ChangedbMod()
        {
            App.Document doc = App.Application.DocumentManager.MdiActiveDocument;
            Ed.Editor ed = doc.Editor;

            Ed.PromptStringOptions opts = new Ed.PromptStringOptions("enter base:")
            {
                AllowSpaces = true
            };

            Ed.PromptResult pr = ed.GetString(opts);

            if (Ed.PromptStatus.OK == pr.Status)
            {
                if (!string.IsNullOrWhiteSpace(pr.StringResult))
                {
                    MulticadParamManager.SetParam(pr.StringResult, 9);
                }
            }
        }

        [Rtm.CommandMethod("drz_changedb_Info", Rtm.CommandFlags.Session)]
        [Description("Информация о программе, хосте и командах changedb")]
        public static void ListCMD()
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

#if DEBUG

        [Rtm.CommandMethod("drz_notifay", Rtm.CommandFlags.Session)]
        [Description("Отправка уведомления в Multicad")]
        public static void drz_notifay()
        {
            MulticadNotificator.WriteMessage("Hello Multicad");
        }

#endif
    }
}