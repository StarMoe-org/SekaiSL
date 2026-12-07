using System;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyleTMP
{
	public sealed class CharacterStyleTMPSynchronizerAttribute : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizerAttribute
	{
		public CharacterStyleTMPSynchronizerAttribute(global::System.Type attachTargetType, string targetPropertyDisplayName)
			: base(typeof(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP), attachTargetType, targetPropertyDisplayName)
		{
		}
	}
}
