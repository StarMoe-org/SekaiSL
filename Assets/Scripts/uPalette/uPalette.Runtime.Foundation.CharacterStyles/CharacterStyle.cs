using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.CharacterStyles
{
	[global::System.SerializableAttribute]
	public struct CharacterStyle
	{
		public global::UnityEngine.Font font;

		public global::UnityEngine.FontStyle fontStyle;

		public int fontSize;

		public float lineSpacing;

		public static CharacterStyle Default
		{
			get
			{
				global::UnityEngine.Font builtinResource = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Font>("Arial.ttf");
				return new CharacterStyle
				{
					font = builtinResource,
					fontSize = 14,
					lineSpacing = 1f
				};
			}
		}
	}
}
