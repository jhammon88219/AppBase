namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Defines how a page instance should be cached during navigation.
	/// </summary>
	public enum PageCacheMode
	{
		/// <summary>
		/// Page instances are cached and reused. State is preserved between navigations.
		/// This is the default and recommended mode for most pages.
		/// </summary>
		Enabled,

		/// <summary>
		/// Page instances are always created fresh. No state is preserved between navigations.
		/// Use this for pages that should reset completely each time they're visited.
		/// </summary>
		Disabled
	}
}
