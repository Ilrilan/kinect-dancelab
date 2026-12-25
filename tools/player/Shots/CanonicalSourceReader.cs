// Shots/CanonicalSourceReader.cs — чтение поля source из canonical.json записи.
// Вынесено из MainWindow (T111f8sl17, дробление Shots/GameShots.cs по правилу размеров).
using System;
using System.IO;
using System.Text.Json;

namespace DanceLab.Player
{
    /// <summary>Чтение канонического источника: CanonicalSourceReader.ReadCanonicalSource
    /// возвращает строковое поле source из canonical.json записи (как LoadCamRoot —
    /// JsonDocument); нет поля или файл не читается — пустая строка.</summary>
    internal static class CanonicalSourceReader
    {
        /// <summary>Поле source из canonical.json записи (как LoadCamRoot — JsonDocument); нет поля — пусто.</summary>
        internal static string ReadCanonicalSource(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return doc.RootElement.TryGetProperty("source", out var s) && s.ValueKind == JsonValueKind.String
                        ? s.GetString() ?? string.Empty
                        : string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
