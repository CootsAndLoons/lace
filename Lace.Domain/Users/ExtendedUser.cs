using System;

namespace Lace.Domain.Users;

public enum CommunicationPreference
{
    Default,
    Formal,
    Concise,
    Caveman
}
public class ExtendedUser : User
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Location { get; set; }
    public string? Occupation { get; set; }
    public CommunicationPreference? ComPreference { get; set; }
}
