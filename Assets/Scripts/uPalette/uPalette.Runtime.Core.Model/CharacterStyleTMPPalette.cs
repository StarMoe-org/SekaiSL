using System;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public sealed class CharacterStyleTMPPalette : Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP>
	{
		protected override global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP GetDefaultValue()
		{
			return global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP.Default;
		}
	}
}
