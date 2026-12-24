using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты помощников кадра (T111f8sa2, FrameOps): дедупликация по идентификатору
    /// берёт первое вхождение, пустой вход даёт пустой кадр; поиск по идентификатору;
    /// ближайший — меньше глубина, при равенстве — меньший Id.
    /// </summary>
    public class FrameOpsTests
    {
        /// <summary>Человек кадра: глубина, боковое смещение, высота корня.</summary>
        private static PersonAt P(int id, double depthM, double x = 0.0, double y = 1.0)
        {
            return new PersonAt(id, depthM, x, y, null);
        }

        [Fact]
        public void DistinctById_RemovesDuplicates_KeepsFirst()
        {
            var people = new List<PersonAt> { P(1, 2.0), P(2, 3.0), P(1, 5.0) };
            var frame = FrameOps.DistinctById(people);

            Assert.Equal(2, frame.Count);
            Assert.Equal(1, frame[0].Id);
            Assert.Equal(2.0, frame[0].DepthM); // первое вхождение, не второе
            Assert.Equal(2, frame[1].Id);
        }

        [Fact]
        public void DistinctById_NullInput_ReturnsEmptyFrame()
        {
            var frame = FrameOps.DistinctById(null!);
            Assert.NotNull(frame);
            Assert.Empty(frame);
        }

        [Fact]
        public void Find_ReturnsPersonById_OrNothing()
        {
            var frame = FrameOps.DistinctById(new List<PersonAt> { P(1, 2.0), P(2, 3.0, 0.3) });

            var found = FrameOps.Find(frame, 2);
            Assert.True(found.HasValue);
            Assert.Equal(0.3, found.Value.X);

            Assert.False(FrameOps.Find(frame, 9).HasValue);
        }

        [Fact]
        public void Nearer_ByDepth_ThenById()
        {
            Assert.True(FrameOps.Nearer(P(1, 2.0), P(2, 3.0))); // ближе по глубине
            Assert.False(FrameOps.Nearer(P(2, 3.0), P(1, 2.0)));

            Assert.True(FrameOps.Nearer(P(1, 2.0), P(2, 2.0))); // равная глубина — меньший Id
            Assert.False(FrameOps.Nearer(P(2, 2.0), P(1, 2.0)));
        }
    }
}
