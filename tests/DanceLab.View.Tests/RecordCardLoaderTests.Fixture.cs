// RecordCardLoaderTests.Fixture.cs — каноническая фикстура тестов чтения записи (T111f8sl3):
// вынесена из RecordCardLoaderTests.cs по правилу размеров файлов (ревью T112s-c6a, после
// перевода носителей на ICarrierView файл перешёл лимит 200 строк кода).

namespace DanceLab.View.Tests
{
    /// <summary>Каноническая фикстура факта (та же, что в факте Х3): нога 71,3 см.</summary>
    internal static class RecordCardLoaderFixture
    {
        internal const string CanonicalJson = @"{
  ""formatVersion"": 2,
  ""sequence"": ""zz"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""frameCount"": 1,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 },
      ""root"": { ""forward"": 0.0, ""side"": 0.0, ""height"": 0.9, ""heading"": 0.0 } }
  ]
}";
    }
}
