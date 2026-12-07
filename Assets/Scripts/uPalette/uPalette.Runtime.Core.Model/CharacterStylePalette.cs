using System;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public sealed class CharacterStylePalette : Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle>
	{
		protected override global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle GetDefaultValue()
		{
			return global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle.Default;
		}
	}
}
