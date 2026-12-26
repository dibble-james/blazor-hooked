using BlazorHooked;

namespace BlazorHooked.Tests;

public sealed class LoaderStateTests
{
    [Fact]
    public void TryGetFailure_ReturnsFalse_BeforeFirstLoad()
    {
        var state = new LoaderState<string>(Loading: false, Loaded: false, Result: null, Failure: null);

        var failed = state.TryGetFailure(out var failure);

        Assert.False(failed);
        Assert.Null(failure);
    }

    [Fact]
    public void TryGetFailure_ReturnsFalse_AfterSuccessfulNullResult()
    {
        var state = new LoaderState<string?>(Loading: false, Loaded: true, Result: null, Failure: null);

        Assert.True(state.TryGetResult(out var result));
        Assert.Null(result);
        Assert.False(state.TryGetFailure(out var failure));
        Assert.Null(failure);
    }

    [Fact]
    public void TryGetFailure_ReturnsTrue_ForFailedLoad()
    {
        var exception = new InvalidOperationException("Load failed.");
        var state = new LoaderState<string>(Loading: false, Loaded: false, Result: null, Failure: exception);

        var failed = state.TryGetFailure(out var failure);

        Assert.True(failed);
        Assert.Same(exception, failure);
    }
}
