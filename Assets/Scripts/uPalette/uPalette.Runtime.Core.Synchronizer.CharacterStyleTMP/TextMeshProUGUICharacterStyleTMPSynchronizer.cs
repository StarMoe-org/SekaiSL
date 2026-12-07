using TMPro;
using UnityEngine;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyleTMP
{
	[CharacterStyleTMPSynchronizer(typeof(global::TMPro.TextMeshProUGUI), "Character Style")]
	[global::UnityEngine.RequireComponent(typeof(global::TMPro.TextMeshProUGUI))]
	public sealed class TextMeshProUGUICharacterStyleTMPSynchronizer : CharacterStyleTMPSynchronizer<global::TMPro.TextMeshProUGUI>
	{
		private static int _latestRepaintFrame;

		protected internal override uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP GetValue()
		{
			global::TMPro.TMP_FontAsset font = Component.font;
			global::TMPro.FontStyles fontStyle = Component.fontStyle;
			float fontSize = Component.fontSize;
			bool enableAutoSizing = Component.enableAutoSizing;
			float characterSpacing = Component.characterSpacing;
			float wordSpacing = Component.wordSpacing;
			float lineSpacing = Component.lineSpacing;
			float paragraphSpacing = Component.paragraphSpacing;
			return new uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP
			{
				font = font,
				fontStyle = fontStyle,
				fontSize = fontSize,
				enableAutoSizing = enableAutoSizing,
				characterSpacing = characterSpacing,
				wordSpacing = wordSpacing,
				lineSpacing = lineSpacing,
				paragraphSpacing = paragraphSpacing
			};
		}

		protected internal override void SetValue(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP value)
		{
			Component.font = value.font;
			Component.fontStyle = value.fontStyle;
			Component.fontSize = value.fontSize;
			Component.enableAutoSizing = value.enableAutoSizing;
			Component.characterSpacing = value.characterSpacing;
			Component.wordSpacing = value.wordSpacing;
			Component.lineSpacing = value.lineSpacing;
			Component.paragraphSpacing = value.paragraphSpacing;
		}

		protected override bool EqualsToCurrentValue(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP value)
		{
			if ((!(Component.font != null) || !(Component.font.sourceFontFile != value.font.sourceFontFile)) && Component.fontStyle == value.fontStyle && Component.fontSize == value.fontSize && Component.enableAutoSizing != !value.enableAutoSizing && Component.characterSpacing == value.characterSpacing && Component.wordSpacing == value.wordSpacing && Component.lineSpacing == value.lineSpacing && Component.paragraphSpacing == value.paragraphSpacing)
			{
				return true;
			}
			return false;
		}
	}
}
