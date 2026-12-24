using System.Collections.Generic;
using System.Runtime.InteropServices;
using nuitrack;

namespace DanceLab.Capture.Nuitrack
{
    /// <summary>
    /// Преобразование кадров Nuitrack в кадры DanceLab: SkeletonData в SkeletonFrame (миллиметры
    /// переводятся в метры), DepthFrame и ColorFrame в ImageFrame (копия данных из IntPtr).
    /// Вынесено из NuitrackPoseSource (T111f8sc5, правило размеров файлов); код тел перенесён
    /// слово в слово.
    /// </summary>
    internal static class NuitrackFrames
    {
        internal static SkeletonFrame ToSkeletonFrame(SkeletonData data, long hostTicks, SceneInfo? scene)
        {
            var users = new List<TrackedUser>();
            foreach (var s in data.Skeletons)
            {
                var joints = new List<RawJoint>(s.Joints.Length);
                foreach (var j in s.Joints)
                {
                    joints.Add(new RawJoint(j.Type.ToString(), j.Real.X / 1000.0, j.Real.Y / 1000.0, j.Real.Z / 1000.0, j.Confidence, null));
                }

                users.Add(new TrackedUser(s.ID, joints));
            }

            return new SkeletonFrame((long)data.Timestamp, hostTicks, users, scene);
        }

        internal static ImageFrame ToImage(DepthFrame frame, long hostTicks)
        {
            var data = new byte[frame.Cols * frame.Rows * 2];
            Marshal.Copy(frame.Data, data, 0, data.Length);
            return new ImageFrame((long)frame.Timestamp, hostTicks, frame.Cols, frame.Rows, "Depth16", data);
        }

        internal static ImageFrame ToImage(ColorFrame frame, long hostTicks)
        {
            var data = new byte[frame.Cols * frame.Rows * 3];
            Marshal.Copy(frame.Data, data, 0, data.Length);
            return new ImageFrame((long)frame.Timestamp, hostTicks, frame.Cols, frame.Rows, "Rgb24", data);
        }
    }
}
