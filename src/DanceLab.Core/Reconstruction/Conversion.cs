using System.Collections.Generic;

namespace DanceLab.Core.Reconstruction
{
    /// <summary>
    /// Минимальные типы входа Reconstruction (T112s-a1, D1): только члены, которые читают
    /// JointGate, LimbRebuilder и PoseReconstructor. SourceJoint: имя сустава, координаты
    /// в метрах в системе сенсора, уверенность Conf и метка состояния State; SourceUser:
    /// идентификатор человека и его суставы; SourceFrame: время устройства, время хоста
    /// и люди кадра. Перевод внешних представлений в эти типы делает одна функция перевода
    /// на границе, неявные операторы внешних типов делегируют ей; ядро не знает внешних типов.
    /// </summary>
    public sealed class SourceJoint
    {
        public SourceJoint(string name, double x, double y, double z, double? conf = null, string? state = null)
        {
            Name = name;
            X = x;
            Y = y;
            Z = z;
            Conf = conf;
            State = state;
        }

        public string Name { get; }

        public double X { get; }

        public double Y { get; }

        public double Z { get; }

        public double? Conf { get; }

        /// <summary>tracked, inferred, not-tracked или null, если трекер состояние не даёт.</summary>
        public string? State { get; }
    }

    public sealed class SourceUser
    {
        public SourceUser(int id, IReadOnlyList<SourceJoint> joints)
        {
            Id = id;
            Joints = joints;
        }

        public int Id { get; }

        public IReadOnlyList<SourceJoint> Joints { get; }
    }

    /// <summary>Кадр источника позы в минимальном виде: время, люди и их суставы; сцена Reconstruction не читает.</summary>
    public sealed class SourceFrame
    {
        public SourceFrame(long deviceTimeUs, long hostTimeUtcTicks, IReadOnlyList<SourceUser> users)
        {
            DeviceTimeUs = deviceTimeUs;
            HostTimeUtcTicks = hostTimeUtcTicks;
            Users = users;
        }

        public long DeviceTimeUs { get; }

        public long HostTimeUtcTicks { get; }

        public IReadOnlyList<SourceUser> Users { get; }
    }
}
