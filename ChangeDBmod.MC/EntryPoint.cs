using Multicad.Runtime;
using System.Windows;

namespace drz.ChangeDBmod
{
    /// <summary>
    ///
    /// </summary>
    /// <seealso cref="Multicad.Runtime.IExtensionApplication" />
    public class EntryPoint : IExtensionApplication
    {
        /// <summary>
        /// Инициализация модуля при загрузке
        /// </summary>
        public void Initialize()
        {
            MessageBox.Show("Test", "ChangeDBmod.MC", MessageBoxButton.OK, MessageBoxImage.Information);
            CommandInfo.ListInfo();
        }

        /// <summary>
        /// Terminates this instance.
        /// </summary>
        public void Terminate()
        {
            //throw new System.NotImplementedException();
        }
    }
}