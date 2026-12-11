using System.Reflection;

namespace dRz.docProps.Infrastructure;

/// <summary>
/// Формирует сводное текстовое представление сведений о расширении, CAD-хосте и его командах.
/// </summary>
public class AllInfo
{
    /// <summary>
    /// Собирает сведения о расширении, CAD-хосте и доступных командах.
    /// </summary>
    /// <returns>Многострочная строка с информацией о приложении и командах.</returns>
    public static string Info()
    {
        string suf = "";

#if MC
        suf = "MC";   
#endif

        CadInfo ñadInfo = new();

        AddOnInfo addOnInfo = new(Assembly.GetExecutingAssembly());

        string msg = $"Hello {addOnInfo.ToString()} for {ñadInfo.ToString()}\n";

        msg += $"drz_changedb{suf}\tПереключение базы данных Multicad\n";
        msg += $"drz_changedb_Info{suf}\tИнформация о программе, хосте и командах changedb\n";

#if DEBUG

        msg += $"drz_changedb_test{suf}\tОтправка уведомления в Multicad (только в режиме отладки)\n";
#endif
        msg += "------------------------------------------";

        return msg;
    }
}