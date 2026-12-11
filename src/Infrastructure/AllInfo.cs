using System.Reflection;

namespace dRz.docProps.Infrastructure;

public class AllInfo
{
    public static string Info()
    {
        string suf = "";

#if MC
        suf = "MC";   
#endif

        CadInfo сadInfo = new();

        AddOnInfo addOnInfo = new(Assembly.GetExecutingAssembly());

        string msg = $"Hello {addOnInfo.ToString()} for {сadInfo.ToString()}\n";

        msg += $"drz_changedb{suf}\tПереключение базы данных Multicad\n";
        msg += $"drz_changedb_Info{suf}\tИнформация о программе, хосте и командах changedb\n";

#if DEBUG

        msg += $"drz_changedb_test{suf}\tОтправка уведомления в Multicad (только в режиме отладки)\n";
#endif
        msg += "------------------------------------------";

        return msg;
    }
}