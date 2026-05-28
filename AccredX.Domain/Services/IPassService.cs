using AccredX.Domain.Data;

namespace AccredX.Domain.Services;

public interface IPassService
{
    /// <summary>Creates a draft application and returns the new record's ID.</summary>
    Task<PassResult> CreateDraftAsync(
        string            authToken,
        CreatePassRequest request,
        CancellationToken ct = default);

    /// <summary>Creates an application and immediately submits it for approval.</summary>
    Task<PassResult> SubmitAsync(
        string            authToken,
        CreatePassRequest request,
        CancellationToken ct = default);
}
