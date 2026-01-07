using System;

namespace AppBase.Services.Navigation
{
	/// <summary>
	/// Marks a ViewModel property that should be reset to its default value
	/// each time the page is navigated to, even when using cached page instances.
	/// Useful for transient UI state like selections, search text, etc.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class ResetOnNavigateAttribute : Attribute
	{
	}
}
