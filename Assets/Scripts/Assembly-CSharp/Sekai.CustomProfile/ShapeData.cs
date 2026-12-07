using System;
using MessagePack;
using Sekai.UI;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ShapeData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("colorId")]
		public int colorId;

		[global::MessagePack.KeyAttribute("outlineColorId")]
		public int outlineColorId;

		[global::MessagePack.KeyAttribute("alpha")]
		public float alpha;

		[global::MessagePack.KeyAttribute("outlineAlpha")]
		public float outlineAlpha;

		[global::MessagePack.KeyAttribute("outlineSize")]
		public float outlineSize;

		public ShapeData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		
	}
}
