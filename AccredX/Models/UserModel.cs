using System;

namespace AccredX.Models;

public class UserModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Photo { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Organisation { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public List<string> AccessZones { get; set; } = new();
    public List<string> Venues { get; set; } = new();

    public string Status { get; set; } = string.Empty; // Pending / Approved / Rejected

    public Color StatusColor =>
        Status switch
        {
            "Approved" => Colors.Green,
            "Pending" => Colors.Orange,
            "Rejected" => Colors.Red,
            _ => Colors.Gray
        };

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

