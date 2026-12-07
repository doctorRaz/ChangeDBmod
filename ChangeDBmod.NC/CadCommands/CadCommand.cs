using drz.MulticadInterop;
using App = HostMgd.ApplicationServices;
using System.ComponentModel;
using Rtm = Teigha.Runtime;
using Ed = HostMgd.EditorInput;

[assembly: Rtm.CommandClass(typeof(drz.ChangeDBmod.CadCommand))]

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>
    internal class CadCommand : Rtm.IExtensionApplication
    {
        /// <summary>
        /// Инициализирует расширение.
        /// </summary>
        public void Initialize()
        {
#if DEBUG
            drz_notifay();
#endif
        }

        /// <summary>
        /// Завершает работу расширения.
        /// </summary>
        public void Terminate()
        {
        }

        /// <summary>
        /// Переключает базу данных Multicad.
        /// </summary>
        [Rtm.CommandMethod("drz_changedb", Rtm.CommandFlags.Session)]
        [Description("Переключение базы данных Multicad")]
        public void ChangedbMod()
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

#if DEBUG

        [Rtm.CommandMethod("drz_notifay", Rtm.CommandFlags.Session)]
        [Description("Отправка уведомления в Multicad")]
        public void drz_notifay()
        {
            MulticadNotificator.WriteMessage("Hello Multicad");
        }

#endif
    }
}