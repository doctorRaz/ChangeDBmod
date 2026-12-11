using dRz.docProps.NC.CadCommands.Services;
using Teigha.Runtime;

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
            ListCMDInfo.ListCMD();//выводим список команд с описаниями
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