namespace Waffle.Domain;

/// <summary>
/// One line of the developer log. What is kept is the time and the message; a row's identity on screen is the log
/// window's.
/// </summary>
public sealed record DeveloperLogEntry(DateTimeOffset Timestamp, string Message);
