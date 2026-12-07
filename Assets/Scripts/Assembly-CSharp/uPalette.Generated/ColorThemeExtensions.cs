using System;

namespace uPalette.Generated
{
	public static class ColorThemeExtensions
	{
		public static string ToThemeId(this ColorTheme theme)
		{
			if (theme == ColorTheme.sekai_v2)
			{
				return "5da7e055-609a-4aa0-a8d0-58697d9c9dbd";
			}
			throw new global::System.ArgumentOutOfRangeException("theme", theme, null);
		}
	}
}
