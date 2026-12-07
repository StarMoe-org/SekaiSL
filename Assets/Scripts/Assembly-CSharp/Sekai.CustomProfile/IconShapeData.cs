using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class IconShapeData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("colorId")]
		public int colorId;

		[global::MessagePack.KeyAttribute("alpha")]
		public float alpha;

		[global::MessagePack.SerializationConstructorAttribute]
		public IconShapeData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		
	}
}
