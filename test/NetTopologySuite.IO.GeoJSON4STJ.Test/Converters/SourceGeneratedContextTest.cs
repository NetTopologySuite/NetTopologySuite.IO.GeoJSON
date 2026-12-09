using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO.Converters;

using NUnit.Framework;

namespace NetTopologySuite.IO.GeoJSON4STJ.Test.Converters
{
    /// <summary>
    /// Trimmed / Native AOT applications can't use reflection-based metadata, so they configure a
    /// source-generated <see cref="JsonSerializerContext"/> that lists their root types, followed
    /// by <see cref="GeoJsonConverterFactory.TypeInfoResolver"/>.  These tests use such a setup.
    /// </summary>
    [TestFixture]
    public sealed class SourceGeneratedContextTest
    {
        private const string FeatureCollectionJson = "{\"type\":\"FeatureCollection\",\"features\":[{\"type\":\"Feature\",\"id\":7,\"geometry\":{\"type\":\"Point\",\"coordinates\":[1,2]},\"properties\":{\"name\":\"x\",\"pop\":42,\"tags\":{\"a\":1},\"list\":[1,2.5,\"z\",{\"q\":true},null],\"flag\":true}},{\"type\":\"Feature\",\"id\":\"b\",\"geometry\":null,\"properties\":null}]}";

        private static JsonSerializerOptions CreateOptions(bool allowModifyingAttributesTables = false)
        {
            return new JsonSerializerOptions
            {
                Converters = { new GeoJsonConverterFactory(false, null, RingOrientationOption.EnforceRfc9746, allowModifyingAttributesTables) },
                TypeInfoResolverChain = { RootTypesOnlyContext.Default, GeoJsonConverterFactory.TypeInfoResolver },
            };
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FeatureCollectionShouldRoundTrip(bool allowModifyingAttributesTables)
        {
            var options = CreateOptions(allowModifyingAttributesTables);

            var fc = JsonSerializer.Deserialize<FeatureCollection>(FeatureCollectionJson, options);

            Assert.That(fc, Has.Count.EqualTo(2));
            Assert.That(fc[0].Attributes["pop"], Is.EqualTo(42m));
            Assert.That(JsonSerializer.Serialize(fc, options), Is.EqualTo(FeatureCollectionJson));
        }

        [Test]
        public void ClrAttributeValuesShouldBeWritten()
        {
            var attributes = new AttributesTable
            {
                { "i", 1 }, { "l", 2L }, { "d", 1.5 }, { "m", 3.75m }, { "s", "x" }, { "b", false }, { "c", 'c' },
                { "dt", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc) }, { "g", Guid.Empty },
                { "ints", new List<int> { 1, 2 } }, { "doubles", new[] { 1.5, 2.5 } },
                { "objects", new object[] { 1, "a", null, new AttributesTable { { "z", 1 } } } },
                { "bytes", new byte[] { 1, 2 } }, { "point", new Point(1, 2) }, { "line", new LineString(new[] { new Coordinate(0, 0), new Coordinate(1, 1) }) }, { "null", null },
            };
            var fc = new FeatureCollection { new Feature(new Point(3, 4), attributes) };

            string json = JsonSerializer.Serialize(fc, CreateOptions());

            Assert.That(json, Is.EqualTo("{\"type\":\"FeatureCollection\",\"features\":[{\"type\":\"Feature\",\"geometry\":{\"type\":\"Point\",\"coordinates\":[3,4]},\"properties\":{\"i\":1,\"l\":2,\"d\":1.5,\"m\":3.75,\"s\":\"x\",\"b\":false,\"c\":\"c\",\"dt\":\"2020-01-02T03:04:05Z\",\"g\":\"00000000-0000-0000-0000-000000000000\",\"ints\":[1,2],\"doubles\":[1.5,2.5],\"objects\":[1,\"a\",null,{\"z\":1}],\"bytes\":\"AQI=\",\"point\":{\"type\":\"Point\",\"coordinates\":[1,2]},\"line\":{\"type\":\"LineString\",\"coordinates\":[[0,0],[1,1]]},\"null\":null}}]}"));
        }

        [Test]
        public void WritableAttributesTableShouldAcceptClrValues()
        {
            var options = CreateOptions(allowModifyingAttributesTables: true);
            var fc = JsonSerializer.Deserialize<FeatureCollection>(FeatureCollectionJson, options);

            fc[0].Attributes["pop"] = 43;
            fc[0].Attributes.Add("when", new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            ((IList<object>)fc[0].Attributes["list"]).Add(new[] { 1, 2 });

            Assert.That(fc[0].Attributes["pop"], Is.EqualTo(43m));
            Assert.That(JsonSerializer.Serialize(fc, options), Does.Contain("\"pop\":43,").And.Contain("\"list\":[1,2.5,\"z\",{\"q\":true},null,[1,2]],").And.Contain("\"when\":\"2021-01-01T00:00:00Z\""));
        }

        [Test]
        public void TryGetJsonObjectPropertyValueWithoutOptionsShouldUseTheLibraryMetadata()
        {
            var table = (IPartiallyDeserializedAttributesTable)JsonSerializer.Deserialize<IAttributesTable>("{\"list\":[1,\"z\"]}", CreateOptions());

            Assert.That(table.TryGetJsonObjectPropertyValue("list", null, out object[] list) && list.Length == 2);
        }

        [Test]
        public void NullShouldNotConvertToNonNullableValueTypes()
        {
            var options = CreateOptions(allowModifyingAttributesTables: true);
            var table = (IPartiallyDeserializedAttributesTable)JsonSerializer.Deserialize<IAttributesTable>("{\"n\":null}", options);

            Assert.That(table.TryGetJsonObjectPropertyValue("n", options, out int _), Is.False);
        }

    }

    [JsonSerializable(typeof(FeatureCollection))]
    // typed collections and geometries used as attribute values belong to the application's context
    [JsonSerializable(typeof(LineString))]
    [JsonSerializable(typeof(List<int>))]
    [JsonSerializable(typeof(int[]))]
    [JsonSerializable(typeof(double[]))]
    internal partial class RootTypesOnlyContext : JsonSerializerContext
    {
    }
}
