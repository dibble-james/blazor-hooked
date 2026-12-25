using BlazorHooked;

namespace BlazorHooked.Tests;

public sealed class HookComponentBaseTests
{
    [Fact]
    public void HookComponentBase_ImplementsIAsyncDisposable()
    {
        Assert.True(typeof(IAsyncDisposable).IsAssignableFrom(typeof(HookComponentBase)));
    }

    [Fact]
    public async Task DisposeAsync_RunsRegisteredEffectCleanup()
    {
        var component = new DisposalProbe();
        var cleanedUp = false;

        component.RegisterCleanup(() => cleanedUp = true);
        await component.FlushEffectsAsync();

        var asyncDisposable = Assert.IsAssignableFrom<IAsyncDisposable>(component);
        await asyncDisposable.DisposeAsync();

        Assert.True(cleanedUp);
    }

    private sealed class DisposalProbe : HookComponentBase
    {
        public void RegisterCleanup(Action cleanup)
        {
            Hook.UseEffect((CallbackEffect)(() => cleanup));
        }

        public Task FlushEffectsAsync() => OnAfterRenderAsync(firstRender: false);
    }
}
