using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class HonorData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rarity")]
		[global::System.ObsoleteAttribute("Donot used")]
		public int rarity;

		[global::MessagePack.KeyAttribute("fullSize")]
		public bool fullSize;

		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int? honorBackgroundId;

		[global::MessagePack.KeyAttribute("honorWordId")]
		public int? honorWordId;

		public HonorData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		
	}
}
