using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

using NetTopologySuite.Features;

namespace NetTopologySuite.IO.Converters
{
    /// <summary>
    /// Source-generated metadata for the values that appear in GeoJSON "properties" and feature
    /// ids: the types that this library produces when reading, and common scalar types.
    /// Exposed as <see cref="GeoJsonConverterFactory.TypeInfoResolver"/>.
    /// </summary>
    [JsonSerializable(typeof(object))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(bool))]
    [JsonSerializable(typeof(char))]
    [JsonSerializable(typeof(byte))]
    [JsonSerializable(typeof(sbyte))]
    [JsonSerializable(typeof(short))]
    [JsonSerializable(typeof(ushort))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(uint))]
    [JsonSerializable(typeof(long))]
    [JsonSerializable(typeof(ulong))]
    [JsonSerializable(typeof(float))]
    [JsonSerializable(typeof(double))]
    [JsonSerializable(typeof(decimal))]
    [JsonSerializable(typeof(DateTime))]
    [JsonSerializable(typeof(DateTimeOffset))]
    [JsonSerializable(typeof(Guid))]
    [JsonSerializable(typeof(byte[]))]
    [JsonSerializable(typeof(object[]))]
    [JsonSerializable(typeof(List<object>))]
    [JsonSerializable(typeof(JsonElement))]
    [JsonSerializable(typeof(JsonNode))]
    [JsonSerializable(typeof(JsonObject))]
    [JsonSerializable(typeof(JsonArray))]
    [JsonSerializable(typeof(JsonValue))]
    [JsonSerializable(typeof(IAttributesTable))]
    [JsonSerializable(typeof(AttributesTable))]
    [JsonSerializable(typeof(JsonElementAttributesTable))]
    [JsonSerializable(typeof(JsonObjectAttributesTable))]
    [JsonSerializable(typeof(JsonArrayInAttributesTableWrapper))]
    internal partial class StjSerializerContext : JsonSerializerContext
    {
    }
}
