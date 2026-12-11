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
    /// Содержит команды управления базой данных Multicad.
    /// </summary>
    public class ChangedbMod
    {
        /// <summary>
        /// Запрашивает имя базы данных и устанавливает его в параметрах Multicad.
        /// </summary>
        [Rtm.CommandMethod("drz_changedb", Rtm.CommandFlags.Session)]
        [Description("Переключение базы данных Multicad")]
        public static void ChangeDB()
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
    }
}