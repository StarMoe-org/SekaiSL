using System;

namespace uPalette.Generated
{
	public static class GradientThemeExtensions
	{
		public static string ToThemeId(this GradientTheme theme)
		{
			if (theme == GradientTheme.Default)
			{
				return "45527b09-2293-4768-85c4-a3a8ea983103";
			}
			throw new global::System.ArgumentOutOfRangeException("theme", theme, null);
		}
	}
}
