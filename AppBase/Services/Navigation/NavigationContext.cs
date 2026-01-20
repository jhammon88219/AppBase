namespace AppBase.Services.Navigation
{
	public class NavigationContext
	{
		public object? Parameter { get; } // An optional parameter to pass between Pages during navigation.

		public NavigationContext(object? parameter = null)
		{
			Parameter = parameter;
		}
	}
}
