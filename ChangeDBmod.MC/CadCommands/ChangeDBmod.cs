using drz.MulticadInterop;
using Multicad.DatabaseServices;
using Multicad.Runtime;
using System.ComponentModel;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Содержит команды управления базой данных Multicad.
    /// </summary>

    public class ChangeDBmod
    {
        /// <summary>
        /// Запрашивает имя базы данных и устанавливает его в параметрах Multicad.
        /// </summary>
        [Description("Переключение базы данных Multicad")]
        [CommandMethod("drz_changedbMC", CommandFlags.NoCheck | CommandFlags.NoPrefix)]
        public static void ChangedbMC()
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