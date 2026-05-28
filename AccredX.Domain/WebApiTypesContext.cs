using System.Text.Json.Serialization;
using AccredX.Domain.Data;

namespace AccredX.Domain;

[JsonSerializable(typeof(IEnumerable<Order>))]
[JsonSerializable(typeof(Order))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(LoginResponse))]
[JsonSerializable(typeof(ApiEnvelope<LoginResponse>))]
[JsonSerializable(typeof(ApiEnvelope<PassCreatedDto>))]
[JsonSerializable(typeof(ApiEnvelopeError))]
[JsonSerializable(typeof(CreatePassRequest))]
[JsonSerializable(typeof(PassCreatedDto))]
public partial class WebApiTypesContext : JsonSerializerContext { }