using System;
using System.Reflection;

namespace dRz.docProps.Infrastructure;

/// <summary>
/// Формирует текстовое представление сведений о сборке расширения.
/// </summary>
public class AddOnInfo
{
    private readonly Assembly _asm;

    /// <summary>
    /// Создаёт объект сведений для сборки, из которой выполняется вызов.
    /// </summary>
    public AddOnInfo() : this(Assembly.GetExecutingAssembly())
    {
    }

    /// <summary>
    /// Создаёт объект сведений для указанной сборки.
    /// </summary>
    /// <param name="asm">Сборка, метаданные которой требуется отобразить.</param>
    public AddOnInfo(Assembly asm)
    {
        _asm = asm;
    }

    /// <summary>
    /// Возвращает название сборки, её полную версию и дату релиза.
    /// </summary>
    /// <returns>Строка со сведениями о сборке.</returns>
    public override string ToString()
    {
        // Читаем метаданные один раз, не выделяя отдельные свойства для значений,
        // которые используются только при формировании этой строки.
        string title = _asm.GetCustomAttribute<AssemblyTitleAttribute>()?.Title ?? string.Empty;
        Version version = _asm.GetName().Version ?? new Version(0, 0, 0);

        // Дата релиза кодируется в номере сборки и ревизии: дни от 01.01.2000 и двухсекундные интервалы.
        DateTime releaseDate = new DateTime(2000, 1, 1)
            .AddDays(version.Build)
            .AddSeconds(version.Revision * 2);

#if DEBUG
        string dateRelies = releaseDate.ToString();
#else
        string dateRelies = releaseDate.ToLongDateString();
#endif

        // Формат строки оставлен прежним для совместимости с выводом команды информации.
        return $"{title} v.{version.Major}.{version.Minor}.{version.Build}.{version.Revision}({dateRelies})";
    }
}