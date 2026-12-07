using System;
using MessagePack;
using TMPro;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class TextData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("text")]
		public string text = string.Empty;

		[global::MessagePack.KeyAttribute("fontId")]
		public int fontId;

		[global::MessagePack.KeyAttribute("type")]
		public int type;

		[global::MessagePack.KeyAttribute("colorId")]
		public int colorId;

		[global::MessagePack.KeyAttribute("size")]
		public float size;

		[global::MessagePack.KeyAttribute("outlineColorId")]
		public int outlineColorId;

		[global::MessagePack.KeyAttribute("outlineSize")]
		public float outlineSize;

		[global::MessagePack.KeyAttribute("lineSpacing")]
		public float lineSpacing;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::TMPro.TextAlignmentOptions AligmentType => (global::TMPro.TextAlignmentOptions)type;

		public TextData()
		{
			objectData = new ObjectData();
			text = string.Empty;
			colorId = 0;
			size = 0f;
			outlineColorId = 0;
			outlineSize = 0f;
			lineSpacing = 0f;
			fontId = 0;
			type = 513;
		}

		
	}
}
