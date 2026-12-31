// IRecordCardHost.cs — объединение поверхностей карточки по потребителям (T112a4-b,
// specs/player/arch-critic-t109-change.md, К6): собственных членов нет, состав поверхностей
// в файлах IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardSpeedHost,
// IRecordCardStartHost.

namespace DanceLab.Player
{
    /// <summary>Объединение поверхностей окна карточки записи (T112a4-b): для окна и заглушек
    /// тестов, через которые идут несколько потребителей.</summary>
    internal interface IRecordCardHost : IRecordCardFeatureHost, IRecordCardLoaderHost, IRecordCardSpeedHost, IRecordCardStartHost
    {
    }
}
