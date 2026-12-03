namespace StudentManager.App.Services;

/// <summary>
/// Represents the outcome of a single authentication attempt.
/// </summary>
public sealed class LoginAttemptResult
{
    public bool Succeeded { get; }
    public bool IsLockedOut { get; }
    public int FailedAttempts { get; }
    public int RemainingAttempts { get; }

    public LoginAttemptResult(bool succeeded, bool isLockedOut, int failedAttempts, int maxAttempts)
    {
        Succeeded = succeeded;
        IsLockedOut = isLockedOut;
        FailedAttempts = failedAttempts;
        RemainingAttempts = Math.Max(0, maxAttempts - failedAttempts);
    }
}
