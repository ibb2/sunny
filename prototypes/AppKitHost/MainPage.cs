using System.Globalization;

namespace AppKitHost;

public class MainPage : ContentPage
{
	private readonly LibraryState _state = new();
	private readonly CollectionView _books;
	private readonly Label _heading = new() { FontSize = 30, FontAttributes = FontAttributes.Bold };
	private readonly Label _count = new() { FontSize = 13, Opacity = 0.75, VerticalOptions = LayoutOptions.Center };
	private readonly Label _selection = new() { FontSize = 13, Opacity = 0.75 };
	private readonly Button _sort = new() { Text = "Title: A–Z" };
	private bool _updatingResults;

	public int? SelectedBookId => _state.SelectedId;

	public MainPage()
	{
		Title = "Library Browser";
		_books = new CollectionView
		{
			SelectionMode = SelectionMode.Single,
			EmptyView = new Label { Text = "No matching books", Margin = new Thickness(12, 18) },
			ItemTemplate = new DataTemplate(CreateBookRow),
		};
		_books.SelectionChanged += (_, args) =>
		{
			if (_updatingResults)
				return;

			_state.SelectedId = (args.CurrentSelection.FirstOrDefault() as Book)?.Id;
			OnPropertyChanged(nameof(SelectedBookId));
			UpdateSelection();
		};

		_sort.Clicked += (_, _) =>
		{
			_state.Descending = !_state.Descending;
			_sort.Text = _state.Descending ? "Title: Z–A" : "Title: A–Z";
			UpdateResults();
		};

		var summary = new Grid { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)] };
		summary.Add(_count, 0);
		summary.Add(_sort, 1);

		var layout = new Grid
		{
			Padding = new Thickness(28, 22),
			RowSpacing = 12,
			RowDefinitions = [new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
		};
		layout.Add(_heading, 0, 0);
		layout.Add(summary, 0, 1);
		layout.Add(_books, 0, 2);
		layout.Add(_selection, 0, 3);
		Content = layout;

		MacLibraryToolbar.Configure(this, Search);
		UpdateResults();
	}

	internal void ShowCollection(string? collection)
	{
		_state.Collection = collection;
		UpdateResults();
	}

	private void Search(string query)
	{
		_state.Query = query;
		UpdateResults();
	}

	private void UpdateResults()
	{
		var results = _state.GetResults();
		_heading.Text = _state.Collection ?? "All books";
		_count.Text = results.Length == 1 ? "1 book" : $"{results.Length} books";
		_updatingResults = true;
		try
		{
			_books.SelectedItem = null;
			_books.ItemsSource = results;
			_books.SelectedItem = results.FirstOrDefault(book => book.Id == _state.SelectedId);
		}
		finally
		{
			_updatingResults = false;
		}
		UpdateSelection();
	}

	private void UpdateSelection()
	{
		_selection.Text = _books.SelectedItem is Book book ? $"Selected: {book.Title}" : "No book selected";
	}

	private View CreateBookRow()
	{
		var title = new Label { FontSize = 16, FontAttributes = FontAttributes.Bold };
		title.SetBinding(Label.TextProperty, nameof(Book.Title));
		var author = new Label { FontSize = 13, Opacity = 0.75 };
		author.SetBinding(Label.TextProperty, nameof(Book.Author));
		var collection = new Label { FontSize = 12, Opacity = 0.75, VerticalOptions = LayoutOptions.Center };
		collection.SetBinding(Label.TextProperty, nameof(Book.Collection));

		var selected = new Label
		{
			Text = "✓",
			FontSize = 16,
			WidthRequest = 18,
			VerticalOptions = LayoutOptions.Center,
			HorizontalTextAlignment = TextAlignment.Center,
		};
		selected.SetBinding(Label.IsVisibleProperty, new MultiBinding
		{
			Bindings = [new Binding(nameof(Book.Id)), new Binding(nameof(SelectedBookId), source: this)],
			Converter = new BookSelectionConverter(),
		});

		var row = new Grid
		{
			Padding = new Thickness(12, 9),
			ColumnSpacing = 16,
			ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto), new(new GridLength(18))],
		};
		row.Add(new VerticalStackLayout { Spacing = 3, Children = { title, author } }, 0);
		row.Add(collection, 1);
		row.Add(selected, 2);
		return row;
	}

	private sealed class BookSelectionConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
			=> values is [int bookId, int selectedId] && bookId == selectedId;

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
			=> throw new NotSupportedException();
	}
}
