using System;
using TMPro;
using UnityEngine;

namespace uPalette.Runtime.Foundation.CharacterStyles
{
	[global::System.SerializableAttribute]
	public struct CharacterStyleTMP
	{
		public global::TMPro.TMP_FontAsset font;

		public global::TMPro.FontStyles fontStyle;

		public float fontSize;

		public bool enableAutoSizing;

		public float characterSpacing;

		public float wordSpacing;

		public float lineSpacing;

		public float paragraphSpacing;

		public static CharacterStyleTMP Default
		{
			get
			{
				global::TMPro.TMP_FontAsset tMP_FontAsset = ((!(global::TMPro.TMP_Settings.defaultFontAsset == null)) ? global::TMPro.TMP_Settings.defaultFontAsset : global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Fonts & Materials/LiberationSans SDF"));
				return new CharacterStyleTMP
				{
					font = tMP_FontAsset,
					fontSize = 36f
				};
			}
		}
	}
}
