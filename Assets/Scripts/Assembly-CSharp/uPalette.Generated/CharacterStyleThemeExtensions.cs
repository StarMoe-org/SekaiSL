using System;

namespace uPalette.Generated
{
	public static class CharacterStyleThemeExtensions
	{
		public static string ToThemeId(this CharacterStyleTheme theme)
		{
			if (theme == CharacterStyleTheme.Default)
			{
				return "dfc377bc-5005-44e1-bc95-6385291146fa";
			}
			throw new global::System.ArgumentOutOfRangeException("theme", theme, null);
		}
	}
}
