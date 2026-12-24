using System.Runtime.CompilerServices;

// T111f8sa7: внутренние типы дробления PoseReconstructor (V, LimbState, JointGate, ElbowSolver,
// LimbRebuilder) открыты тестам DanceLab.Core.Tests по образцу существующего InternalsVisibleTo
// в DanceLab.Capture.Kinect (KinectPoseSource.cs). Новый файл, существующие файлы не меняются.
[assembly: InternalsVisibleTo("DanceLab.Core.Tests")]
