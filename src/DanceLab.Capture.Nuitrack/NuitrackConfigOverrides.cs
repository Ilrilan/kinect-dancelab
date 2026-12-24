using System;
using System.Collections.Generic;

namespace DanceLab.Capture.Nuitrack
{
    /// <summary>
    /// Применение пользовательских переопределений конфига Nuitrack: значение "?" только читает конфиг
    /// (диагностика), ошибка записи или чтения пишется в результаты текстом. Вынесено из
    /// NuitrackPoseSource (T111f8sc5, правило размеров файлов); доступ к конфигу передан делегатами,
    /// чтобы логика тестировалась без SDK и живого сенсора.
    /// </summary>
    internal static class NuitrackConfigOverrides
    {
        internal static void Apply(
            IEnumerable<KeyValuePair<string, string>> overrides,
            IDictionary<string, string> results,
            Action<string, string> setValue,
            Func<string, string> getValue)
        {
            foreach (var kv in overrides)
            {
                try
                {
                    if (kv.Value != "?")
                    {
                        setValue(kv.Key, kv.Value);
                    }

                    results[kv.Key] = getValue(kv.Key);
                }
                catch (System.Exception ex)
                {
                    results[kv.Key] = "ошибка: " + ex.Message;
                }
            }
        }
    }
}
