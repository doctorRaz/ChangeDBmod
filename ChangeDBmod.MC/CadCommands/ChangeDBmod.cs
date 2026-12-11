using drz.MulticadInterop;
using Multicad.DatabaseServices;
using Multicad.Runtime;
using System.ComponentModel;

[assembly: CommandClass(typeof(drz.ChangeDBmod.ChangeDBmod))]

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>

    public class ChangeDBmod
    {
        /// <summary>
        /// Переключает базу данных Multicad.
        /// </summary>
        [Description("Переключение базы данных Multicad")]
        [CommandMethod("drz_changedbMC", CommandFlags.NoCheck | CommandFlags.NoPrefix)]
        public static void ChangedMC()
        {
            //https://developer.nanocad.ru/redmine/boards/4/topics/847?r=1246#message-1246

            InputJig jig = new InputJig();

            string promt = jig.GetText("enter base:", true);

            if (!string.IsNullOrWhiteSpace(promt))
            {
                MulticadParamManager.SetParam(promt, 9);
            }
        }
    }
}