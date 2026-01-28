namespace AppBase.Services.Dialog
{
	/// <summary>
	/// Represents the user's choice from a dialog.
	/// </summary>
	public enum DialogResult
	{
		/// <summary>
		/// User clicked the primary button.
		/// </summary>
		Primary,
		/// <summary>
		/// User clicked the secondary button.
		/// </summary>
		Secondary,
		/// <summary>
		/// User clicked cancel or closed the dialog.
		/// </summary>
		Cancel
	}
}
