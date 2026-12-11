using System.Reflection;

#if AC

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

#elif NC

using HostMgd.ApplicationServices;
using HostMgd.EditorInput;

#endif

namespace dRz.docProps.Infrastructure;

/// <summary>
///
/// </summary>
public class CmdInfo
{
    public static void ListCMD()
    {
        CadInfo сadInfo = new();

        AddOnInfo addOnInfo = new(Assembly.GetExecutingAssembly());

        string msg = $"Hello {addOnInfo.ToString()} for {сadInfo.ToString()}\n";

        msg += "drz_changedb\tПереключение базы данных Multicad\n";

#if DEBUG

        msg += "drz_notifay\tОтправка уведомления в Multicad (только в режиме отладки)\n";
#endif
        msg += "------------------------------------------";

        Document doc = Application.DocumentManager.MdiActiveDocument;

        if (doc == null)
        {
            Application.ShowAlertDialog(msg);

            return;
        }

        Editor ed = doc.Editor;

        ed.WriteMessage(msg);
    }
}