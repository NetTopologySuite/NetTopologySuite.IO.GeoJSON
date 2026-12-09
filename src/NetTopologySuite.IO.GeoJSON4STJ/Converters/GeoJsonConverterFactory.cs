using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;

namespace NetTopologySuite.IO.Converters
{
    /// <inheritdoc cref="JsonConverterFactory"/>>
    public class GeoJsonConverterFactory : JsonConverterFactory
    {
        private const bool DefaultWriteGeometryBBox = false;
        private const RingOrientationOption DefaultRingOrientationOption = RingOrientationOption.EnforceRfc9746;
        private const bool DefaultAllowModifyingAttributesTables = false;

        /// <summary>
        /// The default name that, when seen on <see cref="IAttributesTable"/> or the "properties"
        /// object of a feature, indicates that it should "really" be the feature's "id", not stored
        /// in "properties" as-is.
        /// </summary>
        public static readonly string DefaultIdPropertyName = "_NetTopologySuite_id";

        /// <summary>
        /// Gets the metadata for the values that appear in GeoJSON "properties" and feature ids:
        /// the types that the converters produce when reading (e.g., <see cref="decimal"/>,
        /// <see cref="JsonElementAttributesTable"/>, <see cref="T:object[]"/>) and common scalar
        /// types.
        /// <para/>
        /// Applications that use source-generated metadata, such as trimmed or Native AOT
        /// applications, add this resolver after their own context:
        /// <code>
        /// var options = new JsonSerializerOptions
        /// {
        ///     Converters = { new GeoJsonConverterFactory() },
        ///     TypeInfoResolverChain = { MyJsonContext.Default, GeoJsonConverterFactory.TypeInfoResolver },
        /// };
        /// </code>
        /// Listing your root GeoJSON type (e.g., <see cref="FeatureCollection"/>) in your own
        /// context covers the geometries, features and attribute tables nested in it. Other types
        /// used as attribute values belong in your context, too: your own types, enums, typed
        /// collections (e.g., <c>List&lt;int&gt;</c>) and geometries (e.g., <see cref="LineString"/>).
        /// </summary>
        public static IJsonTypeInfoResolver TypeInfoResolver => StjSerializerContext.Default;

        private static readonly HashSet<Type> GeometryTypes = new HashSet<Type>
        {
            typeof(Geometry),
            typeof(Point),
            typeof(LineString),
            typeof(Polygon),
            typeof(MultiPoint),
            typeof(MultiLineString),
            typeof(MultiPolygon),
            typeof(GeometryCollection),
        };

        private readonly GeometryFactory _factory;

        private readonly bool _writeGeometryBBox;

        private readonly string _idPropertyName;

        private readonly RingOrientationOption _ringOrientationOption;

        private readonly bool _allowModifyingAttributesTables;

        /// <summary>
        /// Creates an instance of this class using the defaults.
        /// </summary>
        public GeoJsonConverterFactory()
            : this(DefaultWriteGeometryBBox)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the provided <see cref="GeometryFactory"/> and
        /// defaults for other values.
        /// </summary>
        /// <param name="factory"></param>
        public GeoJsonConverterFactory(GeometryFactory factory)
            : this(factory, DefaultWriteGeometryBBox)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the given value for whether or not we should write out
        /// a "bbox" for a plain geometry, feature and feature collection, and defaults for all other values.
        /// </summary>
        /// <param name="writeGeometryBBox"></param>
        public GeoJsonConverterFactory(bool writeGeometryBBox)
            : this(writeGeometryBBox, DefaultIdPropertyName)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the provided <see cref="GeometryFactory"/>, the
        /// given value for whether or not we should write out a "bbox" for a plain geometry,
        /// feature and feature collection, and defaults for all other values.
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="writeGeometryBBox"></param>
        public GeoJsonConverterFactory(GeometryFactory factory, bool writeGeometryBBox)
            : this(factory, writeGeometryBBox, DefaultIdPropertyName)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the given value for whether or not we should write out
        /// a "bbox" for a plain geometry, feature and feature collection, the given "magic" string to signal
        /// when an <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", and
        /// defaults for all other values.
        /// </summary>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        public GeoJsonConverterFactory(bool writeGeometryBBox, string idPropertyName)
            : this(writeGeometryBBox, idPropertyName, DefaultRingOrientationOption)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the provided <see cref="GeometryFactory"/>, the
        /// given value for whether or not we should write out a "bbox" for a plain geometry,
        /// feature and feature collection, the given "magic" string to signal when an
        /// <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", and
        /// defaults for all other values.
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        public GeoJsonConverterFactory(GeometryFactory factory, bool writeGeometryBBox, string idPropertyName)
            : this(factory, writeGeometryBBox, idPropertyName, DefaultRingOrientationOption)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the given value for whether or not we should write out
        /// a "bbox" for a plain geometry, feature and feature collection, the given "magic" string to signal
        /// when an <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", the
        /// <see cref="RingOrientationOption"/> value that indicates how rings should be oriented
        /// when writing them out, and defaults for all other values.
        /// </summary>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        /// <param name="ringOrientationOption"></param>
        public GeoJsonConverterFactory(bool writeGeometryBBox, string idPropertyName, RingOrientationOption ringOrientationOption)
            : this(writeGeometryBBox, idPropertyName, ringOrientationOption, DefaultAllowModifyingAttributesTables)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the provided <see cref="GeometryFactory"/>, the
        /// given value for whether or not we should write out a "bbox" for a plain geometry,
        /// feature and feature collection, the given "magic" string to signal when an
        /// <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", the
        /// <see cref="RingOrientationOption"/> value that indicates how rings should be oriented
        /// when writing them out, and defaults for all other values.
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        /// <param name="ringOrientationOption"></param>
        public GeoJsonConverterFactory(GeometryFactory factory, bool writeGeometryBBox, string idPropertyName,
            RingOrientationOption ringOrientationOption)
            : this(factory, writeGeometryBBox, idPropertyName, ringOrientationOption, DefaultAllowModifyingAttributesTables)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the given value for whether or not we should write out
        /// a "bbox" for a plain geometry, feature and feature collection, the given "magic" string to signal
        /// when an <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", the
        /// <see cref="RingOrientationOption"/> value that indicates how rings should be oriented
        /// when writing them out, and a flag indicating whether or not to use a less efficient
        /// implementation of <see cref="IAttributesTable"/> that can be modified in-place.
        /// </summary>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        /// <param name="ringOrientationOption"></param>
        /// <param name="allowModifyingAttributesTables"></param>
        public GeoJsonConverterFactory(bool writeGeometryBBox, string idPropertyName,
            RingOrientationOption ringOrientationOption, bool allowModifyingAttributesTables)
            : this(NtsGeometryServices.Instance.CreateGeometryFactory(4326), writeGeometryBBox, idPropertyName, ringOrientationOption, allowModifyingAttributesTables)
        {
        }

        /// <summary>
        /// Creates an instance of this class using the provided <see cref="GeometryFactory"/>, the
        /// given value for whether or not we should write out a "bbox" for a plain geometry,
        /// feature and feature collection, the given "magic" string to signal when an
        /// <see cref="IAttributesTable"/> property is actually filling in for a Feature's "id", the
        /// <see cref="RingOrientationOption"/> value that indicates how rings should be oriented
        /// when writing them out, and a flag indicating whether or not to use a less efficient
        /// implementation of <see cref="IAttributesTable"/> that can be modified in-place.
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="writeGeometryBBox"></param>
        /// <param name="idPropertyName"></param>
        /// <param name="ringOrientationOption"></param>
        /// <param name="allowModifyingAttributesTables"></param>
        public GeoJsonConverterFactory(GeometryFactory factory, bool writeGeometryBBox, string idPropertyName,
            RingOrientationOption ringOrientationOption, bool allowModifyingAttributesTables)
        {
            _factory = factory;
            _writeGeometryBBox = writeGeometryBBox;
            _idPropertyName = idPropertyName ?? DefaultIdPropertyName;
            _ringOrientationOption = ringOrientationOption;
            _allowModifyingAttributesTables = allowModifyingAttributesTables;
        }

        ///<inheritdoc cref="JsonConverter.CanConvert(Type)"/>
        public override bool CanConvert(Type typeToConvert)
        {
            return GeometryTypes.Contains(typeToConvert)
                   || typeof(IFeature).IsAssignableFrom(typeToConvert)
                   || typeToConvert == typeof(FeatureCollection)
                   || typeof(IAttributesTable).IsAssignableFrom(typeToConvert);
        }

        ///<inheritdoc cref="JsonConverterFactory.CreateConverter(Type, JsonSerializerOptions)"/>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            if (GeometryTypes.Contains(typeToConvert))
                return new StjGeometryConverter(_factory, _writeGeometryBBox, _ringOrientationOption);
            if (typeToConvert == typeof(FeatureCollection))
                return new StjFeatureCollectionConverter(_writeGeometryBBox);
            if (typeof(IFeature).IsAssignableFrom(typeToConvert))
                return new StjFeatureConverter(_idPropertyName, _writeGeometryBBox);
            if (typeof(IAttributesTable).IsAssignableFrom(typeToConvert))
                return new StjAttributesTableConverter(_idPropertyName, _allowModifyingAttributesTables);

            throw new ArgumentException(nameof(typeToConvert));
        }
    }
}
