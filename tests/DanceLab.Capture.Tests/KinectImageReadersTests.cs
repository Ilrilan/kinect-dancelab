using DanceLab.Capture.Kinect;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Части KinectImageReaders, которым живой сенсор не нужен (T111f8sc3): состояние читателей
    /// до открытия и конвертация глубины uint16 в байты Depth16.
    /// </summary>
    public class KinectImageReadersTests
    {
        [Fact]
        public void IsOpen_FalseUntilOpen_AndCloseWithoutOpenIsSafe()
        {
            var readers = new KinectImageReaders();
            Assert.False(readers.IsOpen);
            readers.Close();
            Assert.False(readers.IsOpen);
        }

        [Fact]
        public void DepthBytes_ConvertsLittleEndian()
        {
            var data = KinectImageReaders.DepthBytes(new ushort[] { 0x0102, 0x0304 });
            Assert.Equal(new byte[] { 0x02, 0x01, 0x04, 0x03 }, data);
        }

        [Fact]
        public void DepthBytes_LengthIsTwiceTheInput()
        {
            var data = KinectImageReaders.DepthBytes(new ushort[] { 0, 1, 2 });
            Assert.Equal(6, data.Length);
        }

        [Fact]
        public void DepthBytes_EmptyInput_GivesEmptyOutput()
        {
            Assert.Empty(KinectImageReaders.DepthBytes(new ushort[] { }));
        }
    }
}
