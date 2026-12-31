using NetTopologySuite.Geometries;
using Newtonsoft.Json;
using NUnit.Framework;

namespace NetTopologySuite.IO.GeoJSON.Test.Issues.NetTopologySuite.IO.GeoJSON
{
    internal class GitHubIssue160
    {
        [GeoJsonIssueNumber(160)]
        [Timeout(10000)]
        [TestCase("{\"type\":\"Polygon\",\"type\":\"Point\",\"coordinates\":[15,60]}")]
        [TestCase("{\"type\":\"GeometryCollection\",\"geometries\":5}")]
        [TestCase("{\"geometries\":[{\"type\":\"Point\",\"geometries\":5}],\"type\":\"GeometryCollection\"}")]
        [TestCase("{\"geometries\":[{\"type\":\"Point\",\"geometries\":5}],\"type\":\"Polygon\",\"coordinates\":[[[15,60],[15.1,60],[15.1,60.1],[15,60]]]}")]
        public void TestMalformedGeometryThrows(string geojson)
        {
            Assert.That(() => new GeoJsonReader().Read<Geometry>(geojson), Throws.InstanceOf<JsonReaderException>());
        }
    }
}
