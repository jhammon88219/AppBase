namespace AppBase.Core.Services.Theme
{
	/// <summary>
	/// WinUI 3 resource key strings injected into Application.Current.Resources.
	/// These are platform identifiers — they do not change unless Microsoft changes WinUI 3.
	/// No design decisions live here.
	/// </summary>
	public static class NativeThemeResourceKeys
	{
		// ── System Accent Colors ──────────────────────────────────────────────────────
		public static class SystemAccentColors
		{
			public const string SystemAccentColor = "SystemAccentColor";
			public const string Light1 = "SystemAccentColorLight1";
			public const string Light2 = "SystemAccentColorLight2";
			public const string Light3 = "SystemAccentColorLight3";
			public const string Dark1 = "SystemAccentColorDark1";
			public const string Dark2 = "SystemAccentColorDark2";
			public const string Dark3 = "SystemAccentColorDark3";
		}
		// ── Background and Surface Fills ──────────────────────────────────────────────
		public static class BackgroundFills
		{
			public const string ApplicationPageBackground = "ApplicationPageBackgroundThemeBrush";
			public const string SolidBase = "SolidBackgroundFillColorBaseBrush";
			public const string SolidSecondary = "SolidBackgroundFillColorSecondaryBrush";
			public const string SolidTertiary = "SolidBackgroundFillColorTertiaryBrush";
			public const string SolidQuarternary = "SolidBackgroundFillColorQuarternaryBrush";
			public const string LayerDefault = "LayerFillColorDefaultBrush";
			public const string LayerAlt = "LayerFillColorAltBrush";
			public const string CardDefault = "CardBackgroundFillColorDefaultBrush";
			public const string CardSecondary = "CardBackgroundFillColorSecondaryBrush";
		}
		// ── Control Fills ─────────────────────────────────────────────────────────────
		public static class ControlFills
		{
			public const string Default = "ControlFillColorDefaultBrush";
			public const string Secondary = "ControlFillColorSecondaryBrush";
			public const string Tertiary = "ControlFillColorTertiaryBrush";
			public const string Disabled = "ControlFillColorDisabledBrush";
			public const string Transparent = "ControlFillColorTransparentBrush";
		}
		// ── Subtle Fills ──────────────────────────────────────────────────────────────
		public static class SubtleFills
		{
			public const string Transparent = "SubtleFillColorTransparentBrush";
			public const string Secondary = "SubtleFillColorSecondaryBrush";
			public const string Tertiary = "SubtleFillColorTertiaryBrush";
			public const string Disabled = "SubtleFillColorDisabledBrush";
		}
		// ── Text Fills ────────────────────────────────────────────────────────────────
		public static class TextFills
		{
			public const string Primary = "TextFillColorPrimaryBrush";
			public const string Secondary = "TextFillColorSecondaryBrush";
			public const string Tertiary = "TextFillColorTertiaryBrush";
			public const string Disabled = "TextFillColorDisabledBrush";
			public const string Inverse = "TextFillColorInverseBrush";
		}
		// ── Strokes ───────────────────────────────────────────────────────────────────
		public static class Strokes
		{
			public const string ControlDefault = "ControlStrokeColorDefaultBrush";
			public const string ControlSecondary = "ControlStrokeColorSecondaryBrush";
			public const string DividerDefault = "DividerStrokeColorDefaultBrush";
			public const string CardDefault = "CardStrokeColorDefaultBrush";
			public const string CardDefaultSolid = "CardStrokeColorDefaultSolidBrush";
		}
		// ── Accent Fills ──────────────────────────────────────────────────────────────
		public static class AccentFills
		{
			public const string Default = "AccentFillColorDefaultBrush";
			public const string Secondary = "AccentFillColorSecondaryBrush";
			public const string Tertiary = "AccentFillColorTertiaryBrush";
			public const string SelectedTextBackground = "AccentFillColorSelectedTextBackgroundBrush";
		}
		// ── Text On Accent ────────────────────────────────────────────────────────────
		public static class TextOnAccent
		{
			public const string Primary = "TextOnAccentFillColorPrimaryBrush";
			public const string Secondary = "TextOnAccentFillColorSecondaryBrush";
			public const string SelectedText = "TextOnAccentFillColorSelectedTextBrush";
		}
		// ── Accent Text ───────────────────────────────────────────────────────────────
		public static class AccentText
		{
			public const string Primary = "AccentTextFillColorPrimaryBrush";
			public const string Secondary = "AccentTextFillColorSecondaryBrush";
			public const string Tertiary = "AccentTextFillColorTertiaryBrush";
		}
		// ── TextControl ───────────────────────────────────────────────────────────────
		public static class TextControl
		{
			public const string Background = "TextControlBackground";
			public const string BackgroundPointerOver = "TextControlBackgroundPointerOver";
			public const string BackgroundFocused = "TextControlBackgroundFocused";
			public const string BackgroundDisabled = "TextControlBackgroundDisabled";
			public const string BorderBrush = "TextControlBorderBrush";
			public const string BorderBrushPointerOver = "TextControlBorderBrushPointerOver";
			public const string BorderBrushFocused = "TextControlBorderBrushFocused";
			public const string BorderBrushDisabled = "TextControlBorderBrushDisabled";
			public const string Foreground = "TextControlForeground";
			public const string ForegroundPointerOver = "TextControlForegroundPointerOver";
			public const string ForegroundFocused = "TextControlForegroundFocused";
			public const string ForegroundDisabled = "TextControlForegroundDisabled";
			public const string HeaderForeground = "TextControlHeaderForeground";
			public const string HeaderForegroundDisabled = "TextControlHeaderForegroundDisabled";
			public const string PlaceholderForeground = "TextControlPlaceholderForeground";
			public const string PlaceholderForegroundPointerOver = "TextControlPlaceholderForegroundPointerOver";
			public const string PlaceholderForegroundFocused = "TextControlPlaceholderForegroundFocused";
			public const string PlaceholderForegroundDisabled = "TextControlPlaceholderForegroundDisabled";
			public const string SelectionHighlightColor = "TextControlSelectionHighlightColor";
			public const string ButtonBackground = "TextControlButtonBackground";
			public const string ButtonBackgroundPointerOver = "TextControlButtonBackgroundPointerOver";
			public const string ButtonBackgroundPressed = "TextControlButtonBackgroundPressed";
			public const string ButtonBorderBrush = "TextControlButtonBorderBrush";
			public const string ButtonBorderBrushPointerOver = "TextControlButtonBorderBrushPointerOver";
			public const string ButtonBorderBrushPressed = "TextControlButtonBorderBrushPressed";
			public const string ButtonForeground = "TextControlButtonForeground";
			public const string ButtonForegroundPointerOver = "TextControlButtonForegroundPointerOver";
			public const string ButtonForegroundPressed = "TextControlButtonForegroundPressed";
		}
		// ── TabView ───────────────────────────────────────────────────────────────────
		public static class TabView
		{
			public const string Background = "TabViewBackground";
			public const string TopBorderBrush = "TabViewTopBorderBrush";
			public const string ItemHeaderBackground = "TabViewItemHeaderBackground";
			public const string ItemHeaderBackgroundPointerOver = "TabViewItemHeaderBackgroundPointerOver";
			public const string ItemHeaderBackgroundPressed = "TabViewItemHeaderBackgroundPressed";
			public const string ItemHeaderBackgroundSelected = "TabViewItemHeaderBackgroundSelected";
			public const string ItemHeaderForeground = "TabViewItemHeaderForeground";
			public const string ItemHeaderForegroundPointerOver = "TabViewItemHeaderForegroundPointerOver";
			public const string ItemHeaderForegroundPressed = "TabViewItemHeaderForegroundPressed";
			public const string ItemHeaderForegroundSelected = "TabViewItemHeaderForegroundSelected";
			public const string ItemHeaderForegroundDisabled = "TabViewItemHeaderForegroundDisabled";
			public const string ItemHeaderBorderBrush = "TabViewItemHeaderBorderBrush";
			public const string ItemHeaderBorderBrushSelected = "TabViewItemHeaderBorderBrushSelected";
			public const string ItemHeaderCloseButtonForeground = "TabViewItemHeaderCloseButtonForeground";
			public const string ItemHeaderCloseButtonForegroundPointerOver = "TabViewItemHeaderCloseButtonForegroundPointerOver";
			public const string ItemHeaderCloseButtonForegroundPressed = "TabViewItemHeaderCloseButtonForegroundPressed";
			public const string ButtonBackground = "TabViewButtonBackground";
			public const string ButtonBackgroundPointerOver = "TabViewButtonBackgroundPointerOver";
			public const string ButtonBackgroundPressed = "TabViewButtonBackgroundPressed";
			public const string ButtonForeground = "TabViewButtonForeground";
			public const string ButtonForegroundPointerOver = "TabViewButtonForegroundPointerOver";
			public const string ButtonForegroundPressed = "TabViewButtonForegroundPressed";
			public const string ItemSeparator = "TabViewItemSeparator";
		}
		// ── ComboBox ──────────────────────────────────────────────────────────────────
		public static class ComboBox
		{
			public const string Background = "ComboBoxBackground";
			public const string BackgroundPointerOver = "ComboBoxBackgroundPointerOver";
			public const string BackgroundPressed = "ComboBoxBackgroundPressed";
			public const string BackgroundDisabled = "ComboBoxBackgroundDisabled";
			public const string BorderBrush = "ComboBoxBorderBrush";
			public const string BorderBrushPointerOver = "ComboBoxBorderBrushPointerOver";
			public const string BorderBrushPressed = "ComboBoxBorderBrushPressed";
			public const string BorderBrushDisabled = "ComboBoxBorderBrushDisabled";
			public const string Foreground = "ComboBoxForeground";
			public const string ForegroundDisabled = "ComboBoxForegroundDisabled";
			public const string ForegroundFocused = "ComboBoxForegroundFocused";
			public const string PlaceholderForeground = "ComboBoxPlaceholderForeground";
			public const string PlaceholderForegroundFocused = "ComboBoxPlaceholderForegroundFocused";
			public const string DropDownGlyphForeground = "ComboBoxDropDownGlyphForeground";
			public const string EditableDropDownGlyphForeground = "ComboBoxEditableDropDownGlyphForeground";
			public const string DropDownBackground = "ComboBoxDropDownBackground";
			public const string DropDownBorderBrush = "ComboBoxDropDownBorderBrush";
			public const string DropDownForeground = "ComboBoxDropDownForeground";
			public const string ItemForeground = "ComboBoxItemForeground";
			public const string ItemForegroundPointerOver = "ComboBoxItemForegroundPointerOver";
			public const string ItemForegroundPressed = "ComboBoxItemForegroundPressed";
			public const string ItemForegroundDisabled = "ComboBoxItemForegroundDisabled";
			public const string ItemForegroundSelected = "ComboBoxItemForegroundSelected";
			public const string ItemBackground = "ComboBoxItemBackground";
			public const string ItemBackgroundPointerOver = "ComboBoxItemBackgroundPointerOver";
			public const string ItemBackgroundPressed = "ComboBoxItemBackgroundPressed";
			public const string ItemBackgroundSelected = "ComboBoxItemBackgroundSelected";
			public const string ItemBackgroundSelectedPointerOver = "ComboBoxItemBackgroundSelectedPointerOver";
			public const string ItemBackgroundSelectedPressed = "ComboBoxItemBackgroundSelectedPressed";
		}
		// ── NavigationView ────────────────────────────────────────────────────────────
		public static class NavigationView
		{
			public const string DefaultPaneBackground = "NavigationViewDefaultPaneBackground";
			public const string TopPaneBackground = "NavigationViewTopPaneBackground";
			public const string ExpandedPaneBackground = "NavigationViewExpandedPaneBackground";
			public const string ItemForeground = "NavigationViewItemForeground";
			public const string ItemForegroundPointerOver = "NavigationViewItemForegroundPointerOver";
			public const string ItemForegroundPressed = "NavigationViewItemForegroundPressed";
			public const string ItemForegroundSelected = "NavigationViewItemForegroundSelected";
			public const string ItemForegroundDisabled = "NavigationViewItemForegroundDisabled";
			public const string ItemForegroundChecked = "NavigationViewItemForegroundChecked";
			public const string ItemForegroundCheckedPointerOver = "NavigationViewItemForegroundCheckedPointerOver";
			public const string ItemForegroundCheckedPressed = "NavigationViewItemForegroundCheckedPressed";
			public const string ItemBackground = "NavigationViewItemBackground";
			public const string ItemBackgroundPointerOver = "NavigationViewItemBackgroundPointerOver";
			public const string ItemBackgroundPressed = "NavigationViewItemBackgroundPressed";
			public const string ItemBackgroundSelected = "NavigationViewItemBackgroundSelected";
			public const string ItemBackgroundSelectedPointerOver = "NavigationViewItemBackgroundSelectedPointerOver";
			public const string ItemBackgroundSelectedPressed = "NavigationViewItemBackgroundSelectedPressed";
			public const string ItemBackgroundDisabled = "NavigationViewItemBackgroundDisabled";
			public const string SelectionIndicatorForeground = "NavigationViewSelectionIndicatorForeground";
			public const string ContentBackground = "NavigationViewContentBackground";
		}
	}
}
