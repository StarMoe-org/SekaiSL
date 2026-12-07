using System;
using MessagePack;
using TMPro;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateTextData : global::System.IEquatable<global::Sekai.CustomProfile.GenerateTextData>
	{
		[global::MessagePack.KeyAttribute(0)]
		public string text;

		[global::MessagePack.KeyAttribute(1)]
		public int fontId;

		[global::MessagePack.KeyAttribute(2)]
		public int align;

		[global::MessagePack.KeyAttribute(3)]
		public float fontSize;

		[global::MessagePack.KeyAttribute(4)]
		public float outlineSize;

		[global::MessagePack.KeyAttribute(5)]
		public int outlineColorId;

		[global::MessagePack.KeyAttribute(6)]
		public int fontColorId;

		[global::MessagePack.KeyAttribute(7)]
		public float lineSpacing;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::TMPro.TextAlignmentOptions Align => (global::TMPro.TextAlignmentOptions)align;

		

		public GenerateTextData(string text, int fontId, int align, float fontSize, float outlineSize, int fontColorId, int outlineColorId, float lineSpacing)
		{
			this.text = text;
			this.fontId = fontId;
			this.align = align;
			this.fontSize = fontSize;
			this.outlineSize = outlineSize;
			this.outlineColorId = outlineColorId;
			this.fontColorId = fontColorId;
			this.lineSpacing = lineSpacing;
		}

		public GenerateTextData(TextData data)
		{
			text = data.text;
			int num = data.fontId;
			int type = data.type;
			fontId = num;
			align = type;
			fontSize = data.size;
			outlineSize = data.outlineSize;
			fontColorId = data.colorId;
			outlineColorId = data.outlineColorId;
			lineSpacing = data.lineSpacing;
		}

		public GenerateTextData()
		{
			text = string.Empty;
			fontId = 0;
			align = 0;
			fontSize = 0f;
			outlineSize = 0f;
			lineSpacing = 0f;
			outlineColorId = 0;
			fontColorId = 0;
		}

		public bool Equals(GenerateTextData other)
		{
			if (align == other.align && fontId == other.fontId)
			{
				float num = fontSize;
				float num2 = other.fontSize;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(num2 - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f)))
				{
					float num3 = lineSpacing;
					float num4 = other.lineSpacing;
					if (global::System.Math.Abs(num4 - num3) < ((!(((!(global::System.Math.Abs(num3) > global::System.Math.Abs(num4))) ? global::System.Math.Abs(num4) : global::System.Math.Abs(num3)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num3) > global::System.Math.Abs(num4))) ? global::System.Math.Abs(num4) : global::System.Math.Abs(num3)) * 1E-06f)))
					{
						float num5 = outlineSize;
						float num6 = other.outlineSize;
						if (global::System.Math.Abs(num6 - num5) < ((!(((!(global::System.Math.Abs(num5) > global::System.Math.Abs(num6))) ? global::System.Math.Abs(num6) : global::System.Math.Abs(num5)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num5) > global::System.Math.Abs(num6))) ? global::System.Math.Abs(num6) : global::System.Math.Abs(num5)) * 1E-06f)) && fontColorId == other.fontColorId && outlineColorId == other.outlineColorId)
						{
							return text == other.text;
						}
					}
				}
			}
			return false;
		}
	}
}
