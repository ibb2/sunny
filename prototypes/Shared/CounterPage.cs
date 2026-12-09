namespace SeeItsNative;

record CounterView(string Text, string ButtonText, Action OnClick);

static class CounterPage
{
    public static CounterView Render(CounterState state)
    {
        var (count, setCount) = state.UseState(0);

        return new CounterView(
            Text: $"Counter: {count}",
            ButtonText: "Increment",
            OnClick: () => setCount(n => n + 1)
        );
    }
}