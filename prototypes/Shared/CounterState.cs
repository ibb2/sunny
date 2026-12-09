namespace SeeItsNative;

sealed class CounterState
{
    public event Action? Changed;
    private int? value;

    public (int Count, Action<Func<int, int>> SetCount) UseState(int initial)
    {
        value ??= initial;

        void SetCount(Func<int, int> update)
        {
            value = update(value.Value);
            Changed?.Invoke();
        }
        
        return (value.Value, SetCount);
    }
}