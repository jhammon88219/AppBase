using Microsoft.UI.Xaml;
using System;

namespace AppBase.Core.Services.Windowing
{
	public interface IWindowManagerService
	{
		Window OpenWindow(string pageKey, object? parameter = null, string? title = null);
	}
}
