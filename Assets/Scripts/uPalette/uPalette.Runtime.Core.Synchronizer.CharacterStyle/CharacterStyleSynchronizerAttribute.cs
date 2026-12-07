using System;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyle
{
	public sealed class CharacterStyleSynchronizerAttribute : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizerAttribute
	{
		public CharacterStyleSynchronizerAttribute(global::System.Type attachTargetType, string targetPropertyDisplayName)
			: base(typeof(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle), attachTargetType, targetPropertyDisplayName)
		{
		}
	}
}
