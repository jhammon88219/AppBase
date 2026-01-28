using System.Threading.Tasks;

namespace AppBase.Services.Settings
{
	public interface ISettingsService
	{
		/// <summary>
		/// Holds all the app's settings.
		/// </summary>
		AppSettings Settings { get; }
		/// <summary>
		/// Reset all settings to defaults.
		/// </summary>
		/// <returns></returns>
		Task ResetToDefaultsAsync();
	}
}
