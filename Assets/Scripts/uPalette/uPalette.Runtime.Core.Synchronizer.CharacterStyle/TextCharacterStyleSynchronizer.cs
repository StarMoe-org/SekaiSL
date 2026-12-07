using UnityEngine;
using UnityEngine.UI;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyle
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Text))]
	[CharacterStyleSynchronizer(typeof(global::UnityEngine.UI.Text), "Character Style")]
	public sealed class TextCharacterStyleSynchronizer : CharacterStyleSynchronizer<global::UnityEngine.UI.Text>
	{
		private static int _latestRepaintFrame;

		protected internal override uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle GetValue()
		{
			global::UnityEngine.Font font = Component.font;
			global::UnityEngine.FontStyle fontStyle = Component.fontStyle;
			int fontSize = Component.fontSize;
			float lineSpacing = Component.lineSpacing;
			return new uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle
			{
				font = font,
				fontStyle = fontStyle,
				fontSize = fontSize,
				lineSpacing = lineSpacing
			};
		}

		protected internal override void SetValue(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle value)
		{
			Component.font = value.font;
			Component.fontStyle = value.fontStyle;
			Component.fontSize = value.fontSize;
			Component.lineSpacing = value.lineSpacing;
		}

		protected override bool EqualsToCurrentValue(uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle value)
		{
			if (!(Component.font != value.font))
			{
				if (Component.fontStyle != value.fontStyle)
				{
					return false;
				}
				if (Component.fontSize != value.fontSize)
				{
					return false;
				}
				if (Component.lineSpacing != value.lineSpacing)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
