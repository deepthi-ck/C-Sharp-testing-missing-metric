using System.Diagnostics;

namespace CSharpTesting.Infrastructure.ExternalServices;

public sealed class TraceProbe
{
    public static readonly ActivitySource Source = new("CSharpTesting");

    public Activity? Start(string name) => Source.StartActivity(name);
}
