namespace StudentManager.App.Services;

/// <summary>
/// Validates login credentials and enforces a 3-attempt lockout policy.
/// </summary>
public class LoginService
{
    public const int MaxAttempts = 3;
    private const string ValidUsername = "admin";
    private const string ValidPassword = "1234";

    private int _failedAttempts;

    public int FailedAttempts => _failedAttempts;
    public bool IsLockedOut => _failedAttempts >= MaxAttempts;

    public LoginAttemptResult TryLogin(string username, string password)
    {
        if (IsLockedOut)
        {
            return new LoginAttemptResult(false, true, _failedAttempts, MaxAttempts);
        }

        string trimmedUser = (username ?? string.Empty).Trim();
        if (trimmedUser == ValidUsername && password == ValidPassword)
        {
            _failedAttempts = 0;
            return new LoginAttemptResult(true, false, 0, MaxAttempts);
        }

        _failedAttempts++;
        return new LoginAttemptResult(false, IsLockedOut, _failedAttempts, MaxAttempts);
    }
}
