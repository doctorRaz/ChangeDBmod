using drz.ChangeDBmod;

#if AC
using Autodesk.AutoCAD.Runtime;
#elif NC
using Teigha.Runtime;
#elif MC

using Multicad.Runtime;

#endif

namespace dRz.docProps
{
    /// <summary>
    /// Точка входа расширения docProp, вызываемая nanoCAD при загрузке и выгрузке сборки.
    /// </summary>
    public class EntryPoint : IExtensionApplication
    {
        /// <summary>
        /// Выполняет инициализацию расширения и выводит сведения о доступных командах.
        /// </summary>
        public void Initialize()
        {
            CommandInfo.ListInfo();//выводим список команд с описаниями

#if DEBUG
            TestCommand.drz_notifay();
#endif
        }

        /// <summary>
        /// Выполняет завершение работы расширения.
        /// </summary>
        public void Terminate()
        {
            //throw new NotImplementedException();
        }
    }
}