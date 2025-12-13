using System.Text.Json;
using InsightProxy.Domain.Parsing;

namespace InsightProxy.Application.Parsing;

/// <summary>
/// Defines a contract for parsing raw JSON content into domain trace objects.
/// </summary>
public interface IJsonTraceParser
{
    /// <summary>
    /// Deserializes the current JSON object from the provided reader into a <see cref="FullRawTrace"/>.
    /// </summary>
    /// <param name="reader">
    /// A reference to the mutable <see cref="Utf8JsonReader"/>. 
    /// The reader must be positioned at the start of the object (Token: <c>StartObject</c>). 
    /// This method will advance the reader position to the end of the parsed object.
    /// </param>
    /// <returns>The populated trace object.</returns>
    FullRawTrace DeserializeTrace(ref Utf8JsonReader reader);
}