using Microsoft.UI.Xaml.Controls;
using System;

namespace AppBase.Services.Navigation
{
	//[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	//public sealed class NavigationPageAttribute : Attribute
	//{
	//	public required string Key { get; init; }
	//	public required string DisplayName { get; init; }
	//	public required Symbol Icon { get; init; }
	//	public required int Order { get; init; }
	//	public bool IsFooter { get; init; }
	//}

	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class NavigationPageAttribute : Attribute
	{
		public required string Key { get; init; }
		public required string DisplayName { get; init; }
		public required Symbol Icon { get; init; }
		public required int Order { get; init; }
		public bool IsFooter { get; init; }

		/// <summary>
		/// Determines whether page instances should be cached and reused during navigation.
		/// Default is PageCacheMode.Enabled, meaning pages are cached for better performance
		/// and state preservation.
		/// </summary>
		public PageCacheMode CacheMode { get; init; } = PageCacheMode.Enabled;
	}
}
