# GeoJSON

[GeoJSON (RFC 7946)](https://geojson.org) IO module for NTS. 

## GeoJSON4STJ Usage

This is the package for System.Text.Json serialization and deserialization.

### ASP.NET Core Example

Add the `System.Text.Json.Serializer.JsonConverterFactory`, `GeoJsonConverterFactory`, to the `JsonSerializerOptions` when you configure your controllers, MVC, etc in the `ConfigureServices` method of your `Startup.cs` class.

```csharp
public void ConfigureServices(IServiceCollection services) {
  services.AddControllers()
  .AddJsonOptions(options => {
    options.JsonSerializerOptions.Converters.Add(new NetTopologySuite.IO.Converters.GeoJsonConverterFactory());
  });
}
````

### Trimming and Native AOT

The package can be used in trimmed and Native AOT applications. As with any System.Text.Json usage in such applications, provide a source-generated `JsonSerializerContext` for your root types, and add `GeoJsonConverterFactory.TypeInfoResolver` after it for the values that GeoJSON attributes and feature ids contain (numbers, strings, `JsonElement`, `object[]`, nested attribute tables, ...):

```csharp
[JsonSerializable(typeof(FeatureCollection))]
internal partial class MyJsonContext : JsonSerializerContext { }

var options = new JsonSerializerOptions
{
    Converters = { new GeoJsonConverterFactory() },
    TypeInfoResolverChain = { MyJsonContext.Default, GeoJsonConverterFactory.TypeInfoResolver },
};

// the overloads that take JsonTypeInfo<T> don't need reflection and are typed
var featureCollectionInfo = (JsonTypeInfo<FeatureCollection>)options.GetTypeInfo(typeof(FeatureCollection));
var featureCollection = JsonSerializer.Deserialize(json, featureCollectionInfo);
string geoJson = JsonSerializer.Serialize(featureCollection, featureCollectionInfo);
```

Listing your root GeoJSON type covers the geometries, features and attribute tables nested in it. Other types used as attribute values belong in your context as well: your own types, enums, typed collections (e.g. `List<int>`) and geometries (e.g. `LineString`). So do the types you pass to `IPartiallyDeserializedAttributesTable.TryDeserializeJsonObject<T>`/`TryGetJsonObjectPropertyValue<T>`. Pass your options to those methods: without options, a read-only attribute table only covers the values that `GeoJsonConverterFactory.TypeInfoResolver` covers.

The package never falls back to reflection on its own. `JsonSerializer` takes care of that for regular (JIT) applications. If you call the converters from `GeoJsonConverterFactory.CreateConverter` directly, pass options that have a `TypeInfoResolver`: for example `new DefaultJsonTypeInfoResolver()` on JIT, or the resolvers above.

## GeoJSON Usage

**GeoJSON to `Geometry`**:

```c#
var geoJson = "{\"type\":\"Point\",\"coordinates\":[0.0,0.0]}";
Geometry geometry;

var serializer = GeoJsonSerializer.Create();
using (var stringReader = new StringReader(geoJson))
using (var jsonReader = new JsonTextReader(stringReader))
{
    geometry = serializer.Deserialize<Geometry>(jsonReader);
}
```

**`Geometry` to GeoJSON**:

```c#
var geometry = new Point(0, 0);
string geoJson;

var serializer = GeoJsonSerializer.Create();
using (var stringWriter = new StringWriter())
using (var jsonWriter = new JsonTextWriter(stringWriter))
{
    serializer.Serialize(jsonWriter, geometry);
    geoJson = stringWriter.ToString();
}
```

