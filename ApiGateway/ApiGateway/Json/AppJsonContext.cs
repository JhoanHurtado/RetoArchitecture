using System.Text.Json.Serialization;
using ApiGateway.Models;

namespace ApiGateway.Json
{
    // Le decimos al compilador que genere código para estos tipos específicos
    [JsonSerializable(typeof(SignalInput))]
    [JsonSerializable(typeof(SignalEnriched))]
    internal partial class AppJsonContext : JsonSerializerContext
    {
    }
}