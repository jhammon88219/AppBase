namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Contains context information passed to a page during navigation.
	/// </summary>
	public class NavigationContext
	{
		/// <summary>
		/// An optional parameter passed from the source page to the destination page.
		/// </summary>
		public object? Parameter { get; }

		/// <summary>
		/// Creates a new navigation context.
		/// </summary>
		/// <param name="parameter">Optional parameter to pass to the destination page.</param>
		public NavigationContext(object? parameter = null)
		{
			Parameter = parameter;
		}
	}
}
