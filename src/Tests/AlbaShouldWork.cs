namespace Tests;

[ClassDataSource<AlbaFixture>(Shared = SharedType.PerClass)]
public class AlbaShouldWork(AlbaFixture fixture)
{
    [Test]
    public async Task sends_a_command()
    {
        await fixture.Alba.Scenario(_ => { });
    }
}
