namespace AccredX.WebApi.Data;

/// <summary>An accreditation pass application submitted by a user.</summary>
public class AccredApplication
{
    public int      Id     { get; set; }
    public int      UserId { get; set; }
    public AppUser  User   { get; set; } = null!;

    // ── Personal information ──────────────────────────────────────────────
    public string  FirstName    { get; set; } = string.Empty;
    public string  LastName     { get; set; } = string.Empty;
    public string? PopularName  { get; set; }
    public string? Organisation { get; set; }
    public string? Category     { get; set; }
    public string? Profession   { get; set; }
    public string? PhoneNo      { get; set; }
    public string? Email        { get; set; }

    // ── Identification ────────────────────────────────────────────────────
    public string?   PassportNo  { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string?   EmiratesId  { get; set; }
    public string?   Nationality { get; set; }
    public string?   NameArabic  { get; set; }
    public string?   UaepId      { get; set; }

    // ── Access zones (comma-separated list, e.g. "1,2,5,*") ─────────────
    public string? AccessZones { get; set; }

    // ── Status & metadata ─────────────────────────────────────────────────
    public ApplicationStatus Status       { get; set; } = ApplicationStatus.Draft;
    public string?            Remarks     { get; set; }
    public DateTime           CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime?          SubmittedAt { get; set; }
    public DateTime?          ReviewedAt  { get; set; }
    public string?            ReviewedBy  { get; set; }
}

public enum ApplicationStatus
{
    Draft       = 0,
    Submitted   = 1,
    UnderReview = 2,
    Approved    = 3,
    Rejected    = 4,
    Revoked     = 5
}
