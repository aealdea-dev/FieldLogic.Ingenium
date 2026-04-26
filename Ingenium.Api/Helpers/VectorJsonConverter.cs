using System.Text.Json;
using System.Text.Json.Serialization;
using Pgvector;

namespace Ingenium.Api.Helpers;

public class VectorJsonConverter : JsonConverter<Vector>
{
    public override Vector? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // This converts the [0.1, 0.2...] array from the browser into a C# float array
        var floatArray = JsonSerializer.Deserialize<float[]>(ref reader, options);
        return floatArray == null ? null : new Vector(floatArray);
    }

    public override void Write(Utf8JsonWriter writer, Vector value, JsonSerializerOptions options)
    {
        // This converts the C# Vector back into a standard array for the browser to read
        JsonSerializer.Serialize(writer, value.ToArray(), options);
    }
}