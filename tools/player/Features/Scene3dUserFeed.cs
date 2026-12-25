// Features/Scene3dUserFeed.cs — живой кадр 3D-сцены (T111f8sl36): живых людей из кадра
// сессии холст получает на каждом кадре, пока показан экран Scene3d; метка топологии — от
// сессии, без сессии Kinect (S118, T109t2). Вынесено из Features/SceneSetupFeature.cs
// слово в слово: сессия — через ISceneSetupHost, холст — через ISceneSetupView.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Живой кадр 3D-сцены (S118, T109t2): собирает людей последнего кадра сессии
    /// и отдаёт их холсту 3D-сцены с меткой топологии.</summary>
    internal sealed class Scene3dUserFeed
    {
        private readonly ISceneSetupHost host;
        private readonly ISceneSetupView preGame;

        internal Scene3dUserFeed(ISceneSetupHost host, ISceneSetupView preGame)
        {
            this.host = host;
            this.preGame = preGame;
        }

        /// <summary>3D сцена (S118, T109t2): живых людей из кадра холст получает на каждом тике,
        /// пока экран показан; сцена (телевизор, сенсоры, пол, игрок) уже стоит через RebuildScene3d.</summary>
        internal void UpdateScene3d()
        {
            if (host.Stage != Stage.PreGame || preGame.CurrentScreen != PreGameScreen.Scene3d)
            {
                return;
            }

            var s = host.Session;
            var users = new List<(int id, ReconstructedPose pose)>();
            var frame = s?.Latest;
            if (s != null && frame != null)
            {
                foreach (var u in frame.Users)
                {
                    if (s.TryGetUser(u.Id, out var pose, out _))
                    {
                        users.Add((u.Id, pose));
                    }
                }
            }

            preGame.Scene3dCanvas.TrackerId = s?.TrackerId ?? Topology.Kinect;
            preGame.Scene3dCanvas.SetUsers(users);
        }
    }
}
