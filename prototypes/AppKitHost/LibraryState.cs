namespace AppKitHost;

internal sealed record Book(int Id, string Title, string Author, string Collection);

internal sealed class LibraryState
{
	private static readonly Book[] Catalog =
	[
		new(1, "A Pattern Language", "Christopher Alexander et al.", "Architecture"),
		new(2, "Braiding Sweetgrass", "Robin Wall Kimmerer", "Nature"),
		new(3, "Designing Design", "Kenya Hara", "Design"),
		new(4, "In Praise of Shadows", "Jun’ichirō Tanizaki", "Architecture"),
		new(5, "The Design of Everyday Things", "Don Norman", "Design"),
		new(6, "The Hidden Life of Trees", "Peter Wohlleben", "Nature"),
		new(7, "The Living Mountain", "Nan Shepherd", "Nature"),
		new(8, "The Timeless Way of Building", "Christopher Alexander", "Architecture"),
		new(9, "Thinking with Type", "Ellen Lupton", "Design"),
	];

	public string? Collection { get; set; }
	public string Query { get; set; } = string.Empty;
	public bool Descending { get; set; }
	public int? SelectedId { get; set; }

	public Book[] GetResults()
	{
		var query = Query.Trim();
		var matches = Catalog.Where(book =>
			(Collection == null || book.Collection == Collection) &&
			(book.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
			 book.Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
			 book.Collection.Contains(query, StringComparison.OrdinalIgnoreCase)));

		return (Descending
			? matches.OrderByDescending(book => book.Title, StringComparer.OrdinalIgnoreCase)
			: matches.OrderBy(book => book.Title, StringComparer.OrdinalIgnoreCase)).ToArray();
	}
}
