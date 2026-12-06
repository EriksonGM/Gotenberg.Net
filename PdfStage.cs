using System.Text.Json;
using System.Text.Json.Nodes;

namespace Gotenberg.Net;

/// <summary>An operation in a Gotenberg 9.x PDF pipeline.</summary>
public sealed record PdfStage(string Operation, object? Options = null)
{
    internal JsonObject ToJson(JsonSerializerOptions serializerOptions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Operation);
        var stage = new JsonObject { ["op"] = Operation };
        if (Options is null)
            return stage;

        if (JsonSerializer.SerializeToNode(Options, serializerOptions) is not JsonObject fields)
            throw new ArgumentException("Stage options must be a JSON object.", nameof(Options));

        foreach (var (name, value) in fields)
            stage.Add(name, value?.DeepClone());

        return stage;
    }
}
