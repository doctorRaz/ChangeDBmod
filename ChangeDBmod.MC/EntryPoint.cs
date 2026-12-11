using Multicad.Runtime;

namespace drz.ChangeDBmod
{
    /// <summary>
    /// Команды ChangeDBmod.
    /// </summary>

    public class EntryPoint : IExtensionApplication
    {
        public void Initialize()
        {
            CommandInfo.ListInfo();
        }

        public void Terminate()
        {
            //throw new System.NotImplementedException();
        }
    }
}