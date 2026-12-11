using Multicad.Runtime;
using System.Windows;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Точка входа расширения Multicad, вызываемая при загрузке и выгрузке сборки.
    /// </summary>
    public class EntryPoint : IExtensionApplication
    {
        /// <summary>
        /// Выполняет инициализацию расширения и выводит сведения о доступных командах.
        /// </summary>
        public void Initialize()
        {
            CommandInfo.ListInfo();
        }

        /// <summary>
        /// Выполняет завершение работы расширения.
        /// </summary>
        public void Terminate()
        {
            //throw new System.NotImplementedException();
        }
    }
}