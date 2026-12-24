using System;
using System.Collections.Generic;
using DanceLab.Capture.Nuitrack;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Логика применения переопределений конфига Nuitrack (внутренний тип, доступ через
    /// InternalsVisibleTo). Nuitrack подменён делегатами, как в самом типе.
    /// </summary>
    public class NuitrackConfigOverridesTests
    {
        private static (List<string> Sets, Dictionary<string, string> Results) Apply(
            params KeyValuePair<string, string>[] overrides)
        {
            var sets = new List<string>();
            var results = new Dictionary<string, string>();
            NuitrackConfigOverrides.Apply(
                overrides,
                results,
                (key, value) => sets.Add(key + "=" + value),
                key => "cfg:" + key);
            return (sets, results);
        }

        [Fact]
        public void ValueIsSetAndResultRecorded()
        {
            var (sets, results) = Apply(new KeyValuePair<string, string>("k", "v"));
            Assert.Equal(new[] { "k=v" }, sets);
            Assert.Equal("cfg:k", results["k"]);
        }

        [Fact]
        public void QuestionMarkSkipsSetButStillReads()
        {
            var (sets, results) = Apply(new KeyValuePair<string, string>("k", "?"));
            Assert.Empty(sets);
            Assert.Equal("cfg:k", results["k"]);
        }

        [Fact]
        public void SetErrorIsWrittenAsResult()
        {
            var results = new Dictionary<string, string>();
            NuitrackConfigOverrides.Apply(
                new[] { new KeyValuePair<string, string>("k", "v") },
                results,
                (key, value) => throw new InvalidOperationException("boom"),
                key => "cfg:" + key);
            Assert.Equal("ошибка: boom", results["k"]);
        }

        [Fact]
        public void GetErrorIsWrittenAsResult()
        {
            var results = new Dictionary<string, string>();
            NuitrackConfigOverrides.Apply(
                new[] { new KeyValuePair<string, string>("k", "v") },
                results,
                (key, value) => { },
                key => throw new InvalidOperationException("boom"));
            Assert.Equal("ошибка: boom", results["k"]);
        }

        [Fact]
        public void KeysAppliedInOrder()
        {
            var (sets, results) = Apply(
                new KeyValuePair<string, string>("a", "1"),
                new KeyValuePair<string, string>("b", "2"));
            Assert.Equal(new[] { "a=1", "b=2" }, sets);
            Assert.Equal("cfg:a", results["a"]);
            Assert.Equal("cfg:b", results["b"]);
        }
    }
}
