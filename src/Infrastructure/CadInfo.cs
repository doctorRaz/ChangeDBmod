using System;
using System.Diagnostics;
using System.IO;

namespace dRz.docProps.Infrastructure;

/// <summary>
/// Формирует текстовое представление CAD-хоста, в процессе которого загружено приложение.
/// </summary>
public sealed class CadInfo
{
    /// <summary>
    /// Возвращает название CAD-хоста, его версию и разрядность процесса.
    /// </summary>
    /// <returns>Строка с описанием CAD-хоста либо резервное описание при ошибке получения сведений.</returns>
    public override string ToString()
    {
        // Разрядность определяется по текущему процессу и сохраняется даже при ошибке чтения метаданных.
        string architecture = Environment.Is64BitProcess ? "X64" : "X32";

        try
        {
            using Process process = Process.GetCurrentProcess();
            // Environment.ProcessPath заменяет получение пути через Process и резервный WinAPI-вызов.
            string? exePath = process.MainModule?.FileName;

            if (string.IsNullOrEmpty(exePath))
            {
                throw new FileNotFoundException("Не удалось определить путь к CAD-процессу.");
            }

            FileVersionInfo fileInfo = FileVersionInfo.GetVersionInfo(exePath);

            string productName = fileInfo.ProductName ?? "Unknown CAD";
            string fileDescription = fileInfo.FileDescription ?? string.Empty;
            Version productVersion = new(
                fileInfo.ProductMajorPart,
                fileInfo.ProductMinorPart,
                fileInfo.ProductBuildPart,
                fileInfo.ProductPrivatePart);

            string cadName = string.IsNullOrWhiteSpace(fileDescription)
                ? productName
                : fileDescription;

            return $"{cadName} {productVersion}[{architecture}]";
        }
        catch
        {
            // Сохраняем прежний формат fallback, чтобы не менять вывод команды информации.
            return $"CAD (fallback):Unknown CAD 0.0.0.0{architecture}";
        }
    }
}