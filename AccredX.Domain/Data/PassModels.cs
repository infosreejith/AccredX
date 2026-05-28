namespace AccredX.Domain.Data;

/// <summary>Payload sent to POST /api/applications.</summary>
public record CreatePassRequest(
    string    FirstName,
    string    LastName,
    string?   PopularName,
    string?   Organisation,
    string?   Category,
    string?   Profession,
    string?   PhoneNo,
    string?   Email,
    string?   PassportNo,
    DateTime? DateOfBirth,
    string?   EmiratesId,
    string?   Nationality,
    string?   NameArabic,
    string?   UaepId,
    string?   AccessZones,
    string?   Remarks
);

/// <summary>Minimal fields returned after creating/submitting an application.</summary>
public record PassCreatedDto(
    int    Id,
    string Status,
    string FirstName,
    string LastName
);

/// <summary>Domain result of a pass creation or submission operation.</summary>
public record PassResult(
    bool    Success,
    int?    Id           = null,
    string? Status       = null,
    string? ErrorMessage = null
);
