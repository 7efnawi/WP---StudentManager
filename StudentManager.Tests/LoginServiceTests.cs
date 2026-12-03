using StudentManager.App.Services;

namespace StudentManager.Tests;

[TestClass]
public class LoginServiceTests
{
    [TestMethod]
    public void TryLogin_ValidCredentials_ReturnsSuccess()
    {
        var service = new LoginService();
        LoginAttemptResult result = service.TryLogin("admin", "1234");

        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.IsLockedOut);
        Assert.AreEqual(0, result.FailedAttempts);
    }

    [TestMethod]
    public void TryLogin_ThreeWrongAttempts_LocksOutLogin()
    {
        var service = new LoginService();

        LoginAttemptResult r1 = service.TryLogin("admin", "wrong1");
        Assert.IsFalse(r1.Succeeded);
        Assert.IsFalse(r1.IsLockedOut);
        Assert.AreEqual(1, r1.FailedAttempts);

        LoginAttemptResult r2 = service.TryLogin("user", "wrong2");
        Assert.IsFalse(r2.Succeeded);
        Assert.IsFalse(r2.IsLockedOut);
        Assert.AreEqual(2, r2.FailedAttempts);

        LoginAttemptResult r3 = service.TryLogin("admin", "wrong3");
        Assert.IsFalse(r3.Succeeded);
        Assert.IsTrue(r3.IsLockedOut);
        Assert.AreEqual(3, r3.FailedAttempts);

        // Even valid credentials must remain blocked after lockout
        LoginAttemptResult r4 = service.TryLogin("admin", "1234");
        Assert.IsFalse(r4.Succeeded);
        Assert.IsTrue(r4.IsLockedOut);
    }
}
