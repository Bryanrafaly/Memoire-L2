namespace CivicGuide.API.Models;

public sealed record PublicServiceOffice(
    int Id,
    string Name,
    string Type,
    string Address,
    string City,
    string OpeningHours,
    string Phone,
    string Email,
    double Latitude,
    double Longitude);
