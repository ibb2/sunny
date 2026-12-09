using Microsoft.Maui.Controls;

namespace SeeItsNative;

public sealed class CounterHostPage : ContentPage
{
    public CounterHostPage()
    {
        var label = new Label();
        var button = new Button();
        var state = new CounterState();
        Action? onClick = null;

        Content = new VerticalStackLayout
        {
            Spacing = 10,
            Children = { label, button }
        };

        state.Changed += Render;
        button.Clicked += (_, _) => onClick?.Invoke();
        Render();

        void Render()
        {
            var view = CounterPage.Render(state);

            label.Text = view.Text;
            button.Text = view.ButtonText;
            onClick = view.OnClick;
        }
    }
}