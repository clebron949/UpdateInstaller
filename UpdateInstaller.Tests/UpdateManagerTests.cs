using UpdateInstaller.Core;

namespace UpdateInstaller.Tests;

public class UpdateManagerTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void CheckAppVersionTest()
    {
        const string applicationPath = "/Users/clebron949/RiderProjects/FluentBlazor/FluentBlazor/bin/Debug/net9.0/FluentBlazor";
        var version = UpdateManager.GetApplicationVersion(applicationPath);
        Assert.That(version, Is.Not.Null);
    }
}