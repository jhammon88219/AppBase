using Microsoft.UI.Xaml.Controls;

namespace AppBase.Services.Navigation
{
	//public sealed class NavigationItem
	//{
	//	public required string Key { get; init; }
	//	public required string DisplayName { get; init; }
	//	public required Symbol Icon { get; init; }
	//	public required int Order { get; init; }
	//	public bool IsFooter { get; init; }
	//}

	public sealed class NavigationItem
	{
		public required string Key { get; init; }
		public required string DisplayName { get; init; }
		public required Symbol Icon { get; init; }
		public required int Order { get; init; }
		public bool IsFooter { get; init; }
		public PageCacheMode CacheMode { get; init; } = PageCacheMode.Enabled;
	}
}
