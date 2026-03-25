using Alba;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using TUnit.Core.Interfaces;
using Wolverine;

namespace Tests;

// We could either have a fixture for the whole assembly, but all tests would
// share the TestMessageContext, potentially asserting on other test's
// messages.
// Instead, share the fixture per class where the class uses a common
// TestMessageContext.
public class AlbaFixture : IAsyncInitializer, IAsyncDisposable
{
  public IAlbaHost Alba { get; private set; } = null!;
  public TestMessageContext Bus { get; } = new();

  public async Task InitializeAsync()
  {
    TestContext.Current!.Output.WriteLine("Creating Web Fixture");

    JasperFxEnvironment.AutoStartHost = true; // magic

    Alba = await AlbaHost.For<Program>(x =>
    {
      x.UseEnvironment("Tests");

      x.ConfigureServices(services =>
      {
        // Override the Wolverine configuration in the application to run the
        // application in "solo" mode for faster testing cold starts.
        services.RunWolverineInSoloMode();

        // And just for completion, disable all Wolverine external messaging
        // transports.
        services.DisableAllExternalWolverineTransports();

        services.AddSingleton<IMessageContext>(Bus);
      });
    });
  }

  public ValueTask DisposeAsync()
  {
    // Can be null if InitializeAsync() errors out. In this case skip teardown.

    // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
    if (Alba != null)
    {
      return Alba.DisposeAsync();
    }

    return ValueTask.CompletedTask;
  }
}
